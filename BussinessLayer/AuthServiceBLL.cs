using Azure;
using BCrypt.Net;
using DataLayer;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ModelsLayer;
using ModelsLayer.Auth;
using StudentApi.Model.Auth;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace BussinessLayer
{
    /// <summary>Contract of the authentication service used by <c>AuthController</c>.</summary>
    public interface IAuthService
    {
        Task<TokenResponse> LoginAsync(LoginRequest request);
        Task RegisterAsync(RegisterRequest request);
        Task<TokenResponse> RefreshAsync(string refreshToken,string phoneNumber);
        Task<bool> LogoutAsync(string refreshToken, LogoutRequest request);
    }

    /// <summary>
    /// Implements registration, login, refresh-token rotation and logout using BCrypt password hashing and
    /// HS256-signed JWT access tokens (issuer <c>BusBookingSystem</c>, audience <c>BusBookingUsers</c>).
    /// </summary>
    public class AuthServiceBLL : IAuthService
    {
        private readonly IConfiguration _configuration;
        private readonly ICustomersBLL _customers;

        /// <summary>Creates the service.</summary>
        /// <param name="configuration">Application configuration; the key <c>BusBooking_JWT_Key</c> holds the signing secret.</param>
        /// <param name="customers">Customer business service used to read and update customers.</param>
        public AuthServiceBLL(IConfiguration configuration, ICustomersBLL customers)
        {
            _configuration = configuration;
            _customers = customers;
        }

        /// <summary>Validates credentials and issues an access token (30 min) and a refresh token (7 days).</summary>
        /// <param name="request">Phone number and password.</param>
        /// <returns>A <c>TokenResponse</c> with both tokens. The refresh token hash and expiry are stored on the customer.</returns>
        /// <exception cref="System.UnauthorizedAccessException">Unknown phone number or wrong password.</exception>
        /// <exception cref="System.Exception">Phone number or password is blank ("Invalid data"), or the JWT secret is not configured.</exception>
        public async Task<TokenResponse> LoginAsync(LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.PhoneNumber) ||
                string.IsNullOrWhiteSpace(request.Password))
                throw new Exception("Invalid data");

            var client = await _customers.GetGetCustomerByPhoneNumber(request.PhoneNumber);

            if (client == null)
                throw new UnauthorizedAccessException("Invalid credentials");

            if (!BCrypt.Net.BCrypt.Verify(request.Password, client.Password))
                throw new UnauthorizedAccessException("Invalid credentials");

            var accessToken = GenerateAccessToken(client);
            var refreshToken = GenerateRefreshToken();

            client.RefreshTokenHash = BCrypt.Net.BCrypt.HashPassword(refreshToken);
            client.RefreshTokenExpiresAt = DateTime.UtcNow.AddDays(7);
            client.RefreshTokenRevokedAt = null;

            _customers.UpdateRefreshToken(client);

            return new TokenResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken
            };
        }

        /// <summary>Creates a customer with a BCrypt-hashed password, role <c>Client</c> and <c>IsActive = true</c>.</summary>
        /// <param name="request">Registration data. Name, phone, password, date of birth and a country id of at least 1 are required.</param>
        /// <remarks>All exceptions (invalid data, duplicate phone number, database errors) are caught and written to the Windows Event Log (source <c>Application</c>); the method therefore never throws.</remarks>
        public async Task RegisterAsync(RegisterRequest request)
        {
            try {
                if (string.IsNullOrWhiteSpace(request.FullName) ||
                    string.IsNullOrWhiteSpace(request.PhoneNumber) ||
                    string.IsNullOrWhiteSpace(request.Password) || request.DateOfBirth == default(DateTime) || request.CountryId < 1)
                    throw new Exception("Invalid data");

                var existing = await _customers.GetGetCustomerByPhoneNumber(request.PhoneNumber);

                if (existing != null)
                    throw new Exception("Phone number already exists");

                var customer = new Customers
                {
                    FullName = request.FullName,
                    PhoneNumber = request.PhoneNumber,
                    Email = request.Email,
                    DateOfBirth = request.DateOfBirth,
                    CountryId = Convert.ToInt16(request.CountryId),
                    Password = BCrypt.Net.BCrypt.HashPassword(request.Password),
                    IsActive = true,
                    Role = "Client"
                };

                _customers.Register(customer);
            } catch (Exception ex)
            {
                EventLog.WriteEntry("Application","Register Error :" + ex.Message);
            }
        }

       /* public async Task<TokenResponse> RefreshAsync(RefreshRequest request)
        {
            var client = await _customers.GetGetCustomerByPhoneNumber(request.PhoneNumber);

            if (client == null)
                throw new UnauthorizedAccessException("Invalid refresh request");

            if (client.RefreshTokenRevokedAt != null)
                throw new UnauthorizedAccessException("Refresh token is revoked");

            if (client.RefreshTokenExpiresAt == null || client.RefreshTokenExpiresAt <= DateTime.UtcNow)
                throw new UnauthorizedAccessException("Refresh token expired");

            if (!BCrypt.Net.BCrypt.Verify(request.RefreshToken, client.RefreshTokenHash))
                throw new UnauthorizedAccessException("Invalid refresh token");

            var newAccessToken = GenerateAccessToken(client);
            var newRefreshToken = GenerateRefreshToken();

            client.RefreshTokenHash = BCrypt.Net.BCrypt.HashPassword(newRefreshToken);
            client.RefreshTokenExpiresAt = DateTime.UtcNow.AddDays(7);
            client.RefreshTokenRevokedAt = null;

            _customers.UpdateRefreshToken(client);

            return new TokenResponse
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken
            };
        }*/

        /// <summary>Validates the refresh token and returns a new access token and a new (rotated) refresh token.</summary>
        /// <param name="refreshToken">Plain refresh token read from the HttpOnly cookie.</param>
        /// <param name="phoneNumber">Phone number identifying the customer.</param>
        /// <returns>A new <c>TokenResponse</c>; the stored hash and expiry are replaced.</returns>
        /// <exception cref="System.UnauthorizedAccessException">Customer not found, token revoked, expired, or its hash does not match.</exception>
        public async Task<TokenResponse> RefreshAsync(string refreshToken, string phoneNumber)
        {
            // جلب العميل بواسطة refresh token hash
            var client = await _customers.GetGetCustomerByPhoneNumber(phoneNumber);

            if (client == null)
                throw new UnauthorizedAccessException("Invalid refresh request");

            if (client.RefreshTokenRevokedAt != null)
                throw new UnauthorizedAccessException("Refresh token is revoked");

            if (client.RefreshTokenExpiresAt == null || client.RefreshTokenExpiresAt <= DateTime.UtcNow)
                throw new UnauthorizedAccessException("Refresh token expired");

            if (!BCrypt.Net.BCrypt.Verify(refreshToken, client.RefreshTokenHash))
                throw new UnauthorizedAccessException("Invalid refresh token");

            // توليد توكنات جديدة
            var newAccessToken = GenerateAccessToken(client);
            var newRefreshToken = GenerateRefreshToken();

            // تحديث قاعدة البيانات
            client.RefreshTokenHash = BCrypt.Net.BCrypt.HashPassword(newRefreshToken);
            client.RefreshTokenExpiresAt = DateTime.UtcNow.AddDays(7);
            client.RefreshTokenRevokedAt = null;

            _customers.UpdateRefreshToken(client);

            return new TokenResponse
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken
            };
        }

        /// <summary>Revokes the customer's refresh token by setting <c>RefreshTokenRevokedAt</c>.</summary>
        /// <param name="refreshToken">Plain refresh token from the cookie.</param>
        /// <param name="request">Logout request holding the phone number.</param>
        /// <returns><c>true</c> when the token matched and was revoked; otherwise <c>false</c>.</returns>
        public async Task<bool> LogoutAsync(string refreshToken, LogoutRequest request)
        {
            var client = await _customers.GetGetCustomerByPhoneNumber(request.PhoneNumber);

            if (client == null)
                return false;

            if (string.IsNullOrEmpty(refreshToken) || string.IsNullOrEmpty(client.RefreshTokenHash))
                return false;

            bool refreshValid = BCrypt.Net.BCrypt.Verify(refreshToken, client.RefreshTokenHash);

            if (!refreshValid)
                return false;

            client.RefreshTokenRevokedAt = DateTime.UtcNow;

             _customers.UpdateRefreshToken(client);

            return true;
        }


        // ================== Private Helpers ==================
        /// <summary>Builds a signed JWT with the customer id, phone number and role claims, valid for 30 minutes.</summary>
        /// <param name="client">The authenticated customer.</param>
        /// <returns>The serialized JWT.</returns>
        /// <exception cref="System.Exception">The configuration key <c>BusBooking_JWT_Key</c> is missing or blank.</exception>
        private string GenerateAccessToken(Customers client)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, client.CustomerID.ToString()),
                new Claim(ClaimTypes.MobilePhone, client.PhoneNumber),
                new Claim(ClaimTypes.Role, client.Role)
            };

            var secretKey = _configuration["BusBooking_JWT_Key"];

            if (string.IsNullOrWhiteSpace(secretKey))
                throw new Exception("JWT secret key is not configured.");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: "BusBookingSystem",
                audience: "BusBookingUsers",
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        /// <summary>Generates a cryptographically random 64-byte refresh token encoded as Base64.</summary>
        /// <returns>The refresh token string.</returns>
        private static string GenerateRefreshToken()
        {
            var bytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(bytes);
            return Convert.ToBase64String(bytes);
        }
    }
}
