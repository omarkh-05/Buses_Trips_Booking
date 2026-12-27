using BussinessLayer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using ModelsLayer.Auth;
using StudentApi.Model.Auth;
using System.Security.Claims;

namespace BusBookingRestApi.Controllers
{
    // This controller is responsible for authentication-related actions,
    // such as logging in and issuing JWT tokens.
    /// <summary>
    /// REST controller for authentication: registration, login, access-token refresh and logout.
    /// All routes are under <c>api/Auth</c>. Login, Register and Refresh are protected by the
    /// <c>AuthLimiter</c> rate-limiting policy (5 requests per 2 minutes per client IP).
    /// </summary>
    /// <remarks>
    /// The refresh token is never returned in a response body to the caller of Refresh; it is stored in an
    /// <c>HttpOnly</c> cookie named <c>refreshToken</c> (valid for 7 days).
    /// </remarks>
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        /// <summary>Creates the controller with the authentication service injected by the DI container.</summary>
        /// <param name="authService">Service that implements login, registration, refresh and logout.</param>
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        /// <summary>Authenticates a customer by phone number and password and issues JWT tokens.</summary>
        /// <param name="request">Login credentials (<c>PhoneNumber</c> and <c>Password</c>), JSON body.</param>
        /// <returns>
        /// <c>200 OK</c> with a <c>TokenResponse</c> (access token; refresh token also set in the HttpOnly cookie);
        /// <c>400 Bad Request</c> if the phone number or password is empty;
        /// <c>404 Not Found</c> ("Invalid credentials") if the phone number is unknown or the password is wrong;
        /// <c>429 Too Many Requests</c> when the AuthLimiter policy is exceeded.
        /// </returns>
        /// <exception cref="System.UnauthorizedAccessException">Thrown by the service on bad credentials; caught and mapped to 404.</exception>
        [HttpPost("Login")]
        [EnableRateLimiting("AuthLimiter")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.PhoneNumber) || string.IsNullOrEmpty(request.Password))
                    return BadRequest("Phone number and password are required");

                var result = await _authService.LoginAsync(request);


                Response.Cookies.Append("refreshToken", result.RefreshToken, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = false, // in production it must be true
                    SameSite = SameSiteMode.None, // in production it must be SameSiteMode.Strict - مهم عند cross-origin (127.0.0.1:5500 → localhost:7018)
                    Expires = DateTime.UtcNow.AddDays(7),
                    Path = "/"
                });

                return Ok(result);
            }
            catch (UnauthorizedAccessException)
            {
                return NotFound("Invalid credentials");
            }
        }


        /// <summary>Registers a new customer account with the <c>Client</c> role.</summary>
        /// <param name="request">Registration data: full name, phone number, optional email, country id, date of birth and password.</param>
        /// <returns>
        /// <c>200 OK</c> with <c>{ "message": "User registered successfully" }</c>;
        /// <c>400 Bad Request</c> if the body is null or fails DataAnnotations validation;
        /// <c>429 Too Many Requests</c> when the rate limit is exceeded.
        /// </returns>
        /// <remarks>
        /// Known behaviour: <c>AuthServiceBLL.RegisterAsync</c> catches its own exceptions (for example a duplicate
        /// phone number) and logs them to the Windows Event Log, so the success message is also returned in that case.
        /// </remarks>
        [HttpPost("Register")]
        [EnableRateLimiting("AuthLimiter")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            try
            {
                if(request == null)
                {
                    return BadRequest("Invalid registration data");
                }
                await _authService.RegisterAsync(request);
                return Ok(new { message = "User registered successfully" });
            }
            catch (UnauthorizedAccessException)
            {
                return BadRequest("Invalid credentials");
            }
        }


        /*  [HttpPost("Refresh")]
          [EnableRateLimiting("AuthLimiter")]
          [ProducesResponseType(StatusCodes.Status200OK)]
          [ProducesResponseType(StatusCodes.Status403Forbidden)]
          public async Task<IActionResult> Refresh([FromBody] RefreshRequest request)
          {
              try
              {
                  var result = await _authService.RefreshAsync(request);
                  return Ok(result);
              }
              catch (UnauthorizedAccessException ex)
              {
                  return Unauthorized(ex.Message);
              }
          }*/


        /// <summary>Issues a new access token and rotates the refresh token stored in the cookie.</summary>
        /// <param name="request">Body containing the customer's <c>PhoneNumber</c>. The refresh token itself is read from the <c>refreshToken</c> cookie.</param>
        /// <returns>
        /// <c>200 OK</c> with <c>{ "AccessToken": "..." }</c> and a new <c>refreshToken</c> cookie;
        /// <c>400 Bad Request</c> if the phone number is empty;
        /// <c>401 Unauthorized</c> if the cookie is missing, or the token is invalid, revoked or expired.
        /// </returns>
        [HttpPost("Refresh")]
        [EnableRateLimiting("AuthLimiter")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Refresh([FromBody] RefreshRequest request)
        {
            try
            {
                if(string.IsNullOrEmpty(request.PhoneNumber))
                    return BadRequest("Phone number is required");

                // اقرأ refresh token من HttpOnly cookie
                if (!Request.Cookies.TryGetValue("refreshToken", out var refreshToken))
                    throw new UnauthorizedAccessException("Refresh token missing");

                var result = await _authService.RefreshAsync(refreshToken,request.PhoneNumber);

                // ضع refresh token الجديد في HttpOnly cookie
                Response.Cookies.Append("refreshToken", result.RefreshToken, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = false, // in production it must be true
                    SameSite = SameSiteMode.None, // in production it must be SameSiteMode.Strict - مهم عند cross-origin (127.0.0.1:5500 → localhost:7018)
                    Expires = DateTime.UtcNow.AddDays(7),
                    Path= "/"
                });

                return Ok(new { AccessToken = result.AccessToken });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ex.Message);
            }
        }


        /// <summary>Revokes the customer's refresh token and deletes the <c>refreshToken</c> cookie.</summary>
        /// <param name="request">Body containing the customer's <c>PhoneNumber</c>.</param>
        /// <returns>
        /// <c>200 OK</c> ("Logged out successfully");
        /// <c>400 Bad Request</c> if the phone number is empty or the token could not be validated.
        /// </returns>
        /// <exception cref="System.UnauthorizedAccessException">Thrown when the refresh-token cookie is missing (not caught in this action).</exception>
        [HttpPost("Logout")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Logout( [FromBody] LogoutRequest request)
        {
            if (string.IsNullOrEmpty(request.PhoneNumber))
                return BadRequest("Phone number is required");

            if (!Request.Cookies.TryGetValue("refreshToken", out var refreshToken))
                throw new UnauthorizedAccessException("Refresh token missing");

            if (await _authService.LogoutAsync(refreshToken,request))
            {
                Response.Cookies.Delete("refreshToken");
                return Ok("Logged out successfully");
            }

            return BadRequest("Logout Error Try Again");
        }

    }
}
