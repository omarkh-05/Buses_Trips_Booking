# قائمة العناصر الموثّقة (M4)

عدد كتل XML Doc Comments المضافة: **54** (المطلوب ≥ 25) — موزعة على 10 ملفات.

| # | الملف | النوع | التوقيع | الوصف |
|---|---|---|---|---|
| 1 | `ClientOwnerOrAdminHandler.cs` | class/interface | `public class ClientOwnerOrAdminHandler : AuthorizationHandler<ClientOwnerOrAdminRequirement, int>` | Authorization handler for the <c>ClientOwnerOrAdmin</c> policy: succeeds for Admins or for the owner of the resource. |
| 2 | `ClientOwnerOrAdminHandler.cs` | method | `protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, ClientOwnerOrAdminRequirement requirement, int clientId)` | Evaluates the requirement for a customer resource. |
| 3 | `AuthController.cs` | class/interface | `public class AuthController : ControllerBase` | REST controller for authentication: registration, login, access-token refresh and logout. All routes are under <c>api/Auth</c>. Login, Register and Refresh are protected by the <c>AuthLimiter</c> rate-limiting policy (5 requests per 2 minutes per client IP). |
| 4 | `AuthController.cs` | method | `public AuthController(IAuthService authService)` | Creates the controller with the authentication service injected by the DI container. |
| 5 | `AuthController.cs` | method | `public async Task<IActionResult> Login([FromBody] LoginRequest request)` | Authenticates a customer by phone number and password and issues JWT tokens. |
| 6 | `AuthController.cs` | method | `public async Task<IActionResult> Register([FromBody] RegisterRequest request)` | Registers a new customer account with the <c>Client</c> role. |
| 7 | `AuthController.cs` | method | `public async Task<IActionResult> Refresh([FromBody] RefreshRequest request)` | Issues a new access token and rotates the refresh token stored in the cookie. |
| 8 | `AuthController.cs` | method | `public async Task<IActionResult> Logout( [FromBody] LogoutRequest request)` | Revokes the customer's refresh token and deletes the <c>refreshToken</c> cookie. |
| 9 | `BusBookingRestController.cs` | class/interface | `public class BusBookingRestController : ControllerBase` | Main REST controller of the system (<c>api/BusBookingRest</c>): customer profile, trips, booking and tickets, booked seats and countries. |
| 10 | `BusBookingRestController.cs` | method | `public BusBookingRestController(ICustomersBLL customersBLL , IBookingsBLL bookingsBLL)` | Creates the controller with the customer and booking business services. |
| 11 | `BusBookingRestController.cs` | method | `public async Task<ActionResult<Customers>> GetProfile([FromServices] IAuthorizationService authorizationService)` | Returns the profile of the authenticated customer after refreshing their statistics. |
| 12 | `BusBookingRestController.cs` | method | `public async Task<IActionResult> UpdateProfile([FromForm] UpdateProfileDTO dto)` | Updates the authenticated customer's name, phone, email, description and optional profile image. |
| 13 | `BusBookingRestController.cs` | method | `public IActionResult GetCustomerImage(string fileName)` | Returns a customer profile image from <c>wwwroot/images/customers</c>. |
| 14 | `BusBookingRestController.cs` | method | `public ActionResult<IEnumerable<TripDTO>> GetTrips()` | Lists all trips with route, bus, price and available seats. |
| 15 | `BusBookingRestController.cs` | method | `public async Task<ActionResult<IEnumerable<Trip_IDName>>> GetNationaTrips()` | Lists the id and name of national (domestic) trips whose status is <c>On Going</c>. |
| 16 | `BusBookingRestController.cs` | method | `public async Task<ActionResult<IEnumerable<Trip_IDName>>> GetInternationalTrips()` | Lists the id and name of international trips whose status is <c>On Going</c>. |
| 17 | `BusBookingRestController.cs` | method | `public async Task<ActionResult<IEnumerable<string>>> GetAllTripTimes(short tripTimeId)` | Returns the departure times of a trip schedule as <c>HH:mm</c> strings. |
| 18 | `BusBookingRestController.cs` | method | `public async Task<ActionResult<int>> GetTripIdByName(string TripName)` | Resolves a trip id from its unique name. |
| 19 | `BusBookingRestController.cs` | method | `public async Task<IActionResult> GetTotalTripAmount([FromBody] CalculateTotalTripAmount calculateTotal)` | Calculates the total price for a trip and passenger mix. |
| 20 | `BusBookingRestController.cs` | method | `public async Task<ActionResult<TripDTO>> GetTripDTOByName(string TripName)` | Returns the detailed trip record for a trip name (Admin only). |
| 21 | `BusBookingRestController.cs` | method | `public async Task<ActionResult<BookingResponseDTO>> BookFromClient([FromBody] CompleteBookingDTO data)` | Creates a booking with its tickets and payment in one database transaction. |
| 22 | `BusBookingRestController.cs` | method | `public async Task<ActionResult<IEnumerable<BooksDTO>>> GetAllBooksForCustomer()` | Lists the authenticated customer's bookings. |
| 23 | `BusBookingRestController.cs` | method | `public async Task<ActionResult<IEnumerable<BooksDTO>>> GetTicketsForBooking(int bookingId)` | Lists the tickets of one booking owned by the authenticated customer. |
| 24 | `BusBookingRestController.cs` | method | `public async Task<ActionResult<IEnumerable<byte>>> GetBookedSeats(int tripId)` | Returns the seat numbers already booked on a trip. |
| 25 | `BusBookingRestController.cs` | method | `public async Task<IActionResult> GetCountries()` | Lists the countries available for customer registration. |
| 26 | `BusBookingRestController.cs` | method | `public async Task<IActionResult> GetCountrNameById(short countryId)` | Returns a country name by its id. |
| 27 | `AuthServiceBLL.cs` | class/interface | `public interface IAuthService` | Contract of the authentication service used by <c>AuthController</c>. |
| 28 | `AuthServiceBLL.cs` | class/interface | `public class AuthServiceBLL : IAuthService` | Implements registration, login, refresh-token rotation and logout using BCrypt password hashing and HS256-signed JWT access tokens (issuer <c>BusBookingSystem</c>, audience <c>BusBookingUsers</c>). |
| 29 | `AuthServiceBLL.cs` | method | `public AuthServiceBLL(IConfiguration configuration, ICustomersBLL customers)` | Creates the service. |
| 30 | `AuthServiceBLL.cs` | method | `public async Task<TokenResponse> LoginAsync(LoginRequest request)` | Validates credentials and issues an access token (30 min) and a refresh token (7 days). |
| 31 | `AuthServiceBLL.cs` | method | `public async Task RegisterAsync(RegisterRequest request)` | Creates a customer with a BCrypt-hashed password, role <c>Client</c> and <c>IsActive = true</c>. |
| 32 | `AuthServiceBLL.cs` | method | `public async Task<TokenResponse> RefreshAsync(string refreshToken, string phoneNumber)` | Validates the refresh token and returns a new access token and a new (rotated) refresh token. |
| 33 | `AuthServiceBLL.cs` | method | `public async Task<bool> LogoutAsync(string refreshToken, LogoutRequest request)` | Revokes the customer's refresh token by setting <c>RefreshTokenRevokedAt</c>. |
| 34 | `AuthServiceBLL.cs` | method | `private string GenerateAccessToken(Customers client)` | Builds a signed JWT with the customer id, phone number and role claims, valid for 30 minutes. |
| 35 | `AuthServiceBLL.cs` | method | `private static string GenerateRefreshToken()` | Generates a cryptographically random 64-byte refresh token encoded as Base64. |
| 36 | `BookingsBLL.cs` | class/interface | `public interface IBookingsBLL` | Contract of the booking business service used by the REST controller. |
| 37 | `BookingsBLL.cs` | class/interface | `public class BookingsBLL : IBookingsBLL` | Business rules for bookings: pricing, ownership checks, customer statistics and transactional saving. |
| 38 | `BookingsBLL.cs` | method | `public async Task<List<BooksDTO>> GetAllBooksDTOForCustomer(int CustomerID) => await BookingsDLL.GetAllBooksDTOForCustomer(CustomerID);` | Gets the bookings of a customer as display DTOs. |
| 39 | `BookingsBLL.cs` | method | `public async Task<decimal> CalculateTotalAmount(string TripName , decimal adultCount, decimal childCount, decimal disabledCount)` | Computes the booking price: adults and disabled passengers pay the full trip price, children pay 50%. |
| 40 | `BookingsBLL.cs` | method | `public async Task<bool> IsBookingOwnedByCustomer(int bookingId, int customerId)` | Checks that a booking belongs to a customer. |
| 41 | `BookingsBLL.cs` | method | `public async Task<(bool Success, string? ErrorMessage)> UpdateCustomerStats(Customers customer)` | Adds completed, not-yet-counted bookings to the customer's statistics. |
| 42 | `BookingsBLL.cs` | method | `public async Task<bool> SaveCompleteAsync(Bookings bookings ,List<Tickets> tickets, Payments payment)` | Saves a booking, its tickets and its payment atomically. |
| 43 | `CustomersBLL.cs` | class/interface | `public class CustomersBLL : ICustomersBLL` | Business operations on customers, delegating persistence to <c>CustomersDLL</c>. |
| 44 | `CustomersBLL.cs` | method | `public async Task<bool> UpdateProfileWithImage(Customers customer, IFormFile? imageFile)` | Saves an optional new profile image and then persists the customer. |
| 45 | `CustomersBLL.cs` | method | `public bool UpdateRefreshToken(Customers customers)` | Persists the customer's refresh-token hash, expiry and revocation time. |
| 46 | `CustomersBLL.cs` | method | `public Task<Customers?> GetCustomerByID(int customerID)` | Finds a customer by id. |
| 47 | `CustomersBLL.cs` | method | `public Task<Customers?> GetGetCustomerByPhoneNumber(string phoneNumber)` | Finds a customer by phone number (used by login, registration and token refresh). |
| 48 | `TicketsBLL.cs` | method | `public static Task<List<TicketsDTO>> GetTicketByBookingId(int bookingId)` | Gets the tickets of a booking as DTOs. |
| 49 | `TicketsBLL.cs` | method | `public static async Task<List<byte>> AllBookedSeats(int tripId) => await TicketsDLL.AllBookedSeats(tripId);` | Business wrapper returning the booked seat numbers of a trip. |
| 50 | `TripBLL.cs` | method | `public static List<TripDTO> GetTripDTOs() => TripDLL.GetAllDTOTrips();` | Returns all trips as <c>TripDTO</c> (route name, bus, creator and times flattened to strings). |
| 51 | `TripBLL.cs` | method | `public static Task<int> GetTripIDByName(string tripName) => TripDLL.GetTripIDByName(tripName);` | Resolves a trip id from its name. |
| 52 | `BookingsDLL.cs` | method | `public static async Task<bool> IsBookingOwnedByCustomer(int bookingId,int customerId)` | Checks in the database that a booking belongs to a customer. |
| 53 | `BookingsDLL.cs` | method | `public static async Task<bool> SaveBookingWithTicketsAndPaymentAsync(Bookings booking,List<Tickets> tickets,Payments payment)` | Persists a booking, its tickets, the seat deduction and the payment inside one EF Core transaction. |
| 54 | `TicketsDLL.cs` | method | `public static async Task<List<byte>> AllBookedSeats(int tripId)` | Reads the seat numbers of all tickets booked on a trip. |
