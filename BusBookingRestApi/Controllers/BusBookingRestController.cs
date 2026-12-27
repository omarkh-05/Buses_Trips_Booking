using BussinessLayer;
using Castle.Core.Resource;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ModelsLayer;
using ModelsLayer.Api_DTO_S;
using System.Collections.Generic;
using System.Security.Claims;

namespace BusBookingRestApi.Controllers
{
    /// <summary>
    /// Main REST controller of the system (<c>api/BusBookingRest</c>): customer profile, trips,
    /// booking and tickets, booked seats and countries.
    /// </summary>
    /// <remarks>
    /// Endpoints marked <c>[Authorize]</c> require a JWT bearer token; the customer id is always read from the
    /// <c>NameIdentifier</c> claim of the token and never from the request body.
    /// </remarks>
    [ApiController]
    [Route("api/[controller]")]
    public class BusBookingRestController : ControllerBase
    {
        private readonly ICustomersBLL _customersBLL;
        private readonly IBookingsBLL  _bookingBLL;


        /// <summary>Creates the controller with the customer and booking business services.</summary>
        /// <param name="customersBLL">Customer business-logic service.</param>
        /// <param name="bookingsBLL">Booking business-logic service.</param>
        public BusBookingRestController(ICustomersBLL customersBLL , IBookingsBLL bookingsBLL)
        {
            _customersBLL = customersBLL;
            _bookingBLL = bookingsBLL;
        }

        #region Customer
        /// <summary>Returns the profile of the authenticated customer after refreshing their statistics.</summary>
        /// <param name="authorizationService">Authorization service used to evaluate the <c>ClientOwnerOrAdmin</c> policy.</param>
        /// <returns>
        /// <c>200 OK</c> with the <c>Customers</c> entity; <c>400</c> for an invalid token or a failed statistics update;
        /// <c>403 Forbidden</c> if the policy fails; <c>404</c> if the customer does not exist.
        /// </returns>
        /// <remarks>Side effect: completed (<c>Done</c>) bookings not yet counted are added to MoneySpent, DistanceKm and NumberOfCountryVisited.</remarks>
        [Authorize]
        [HttpGet("MyProfile", Name = "Profile")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Customers>> GetProfile([FromServices] IAuthorizationService authorizationService)
        {
            // هذا الكود ضروري 
            // secure api for student project وغاد بحدد الصلاحيات لانه احنا هون بدنا بس صاحب الحساب يوصله لو بدنا صاحب الحساب والادمن بنسوي زي الطريقة الي في مشروع ال Authorization check عشان نتحقق من الكلايم اذا تمام بنروح على الهاندلر عشان ال
            var customerIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isValidCustomerId = int.TryParse(customerIdClaim, out int customerId);

            if (string.IsNullOrEmpty(customerIdClaim) || !isValidCustomerId || customerId < 1)
            {
                return BadRequest("invalid token");
            }

            // Authorization check | [Authorize(Policy = "ClientOwnerOrAdmin")] بس هون بطل الها داعي لانه في
            var authResult = await authorizationService.AuthorizeAsync(User, customerId, "ClientOwnerOrAdmin");
            if (!authResult.Succeeded)
                return Forbid();

            var customer = await _customersBLL.GetCustomerByID(customerId);
            if (customer == null)
            {
                return NotFound("Customer not found");
            }

            await _bookingBLL.GetAllBooksDTOForCustomer(customerId);
            var (updateSuccess, errorMessage) = await _bookingBLL.UpdateCustomerStats(customer);

            if (updateSuccess)
                return Ok(customer); // 200 OK دائماً إذا العميل موجود
            else
                return BadRequest(errorMessage ?? "Error while updating customer stats");
        }

        /// <summary>Updates the authenticated customer's name, phone, email, description and optional profile image.</summary>
        /// <param name="dto">Multipart form data (<c>FullName, PhoneNumber, Email, Description, Image</c>).</param>
        /// <returns><c>200 OK</c> with the updated customer; <c>400</c> for an invalid token, an invalid image or a failed update; <c>404</c> if the customer is not found.</returns>
        [Authorize]
        [HttpPut("UpdateProfile", Name = "UpdateProfile")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateProfile([FromForm] UpdateProfileDTO dto)
        {
            var customerIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(customerIdClaim, out int customerId) || customerId < 1)
                return BadRequest("Invalid token");

            var customer = await _customersBLL.GetCustomerByID(customerId);

            if (customer == null)
                return NotFound("Customer not found");

            // تحديث البيانات الأساسية
            customer.FullName = dto.FullName;
            customer.PhoneNumber = dto.PhoneNumber;
            customer.Email = dto.Email;
            customer.Discription = dto.Description;

            // تحديث الصورة عبر Helper
            bool updated = await _customersBLL.UpdateProfileWithImage(customer, dto.Image);

            if (!updated)
                return BadRequest("Update failed or invalid image");

            return Ok(customer);
        }

        /// <summary>Returns a customer profile image from <c>wwwroot/images/customers</c>.</summary>
        /// <param name="fileName">Stored image file name (a GUID plus extension).</param>
        /// <returns>The image bytes as <c>image/jpeg</c>, or <c>404 Not Found</c> if the file does not exist.</returns>
        [HttpGet("GetCustomerImage/{fileName}")]
        public IActionResult GetCustomerImage(string fileName)
        {
            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "customers", fileName);
            if (!System.IO.File.Exists(path)) return NotFound();
            var contentType = "image/jpeg"; // أو type ديناميكي
            var bytes = System.IO.File.ReadAllBytes(path);
            return File(bytes, contentType);
        }
        #endregion

        #region Trip Endpoints
        /// <summary>Lists all trips with route, bus, price and available seats.</summary>
        /// <returns><c>200 OK</c> with a list of <c>TripDTO</c>, or <c>404 Not Found</c> ("No trips found") when there are none.</returns>
        [HttpGet("GetAllTrips", Name = "GetAllTrips")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<TripDTO>> GetTrips()
        {
            List<TripDTO> trips = TripBLL.GetTripDTOs();
            if (trips.Count > 0)
            {
                return Ok(trips);
            }
            else
            {
                return NotFound("No trips found");
            }
        }

        /// <summary>Lists the id and name of national (domestic) trips whose status is <c>On Going</c>.</summary>
        /// <returns><c>200 OK</c> with <c>Trip_IDName</c> items, or <c>404</c> when none exist.</returns>
        [HttpGet("GetNationalTrips", Name = "GetNationalTrips")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<Trip_IDName>>> GetNationaTrips()
        {
            List<Trip_IDName> NationaTrips = await TripBLL.GetNationalTripsName();
            if (NationaTrips.Count > 0)
            {
                return Ok(NationaTrips);
            }
            else
            {
                return NotFound("No National Trips found");
            }
        }

        /// <summary>Lists the id and name of international trips whose status is <c>On Going</c>.</summary>
        /// <returns><c>200 OK</c> with <c>Trip_IDName</c> items, or <c>404</c> when none exist.</returns>
        [HttpGet("GetInternationalTrips", Name = "GetInternationalTrips")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<Trip_IDName>>> GetInternationalTrips()
        {
            List<Trip_IDName> InterNationaTrips = await TripBLL.GetInterNationalTripsName();
            if (InterNationaTrips.Count > 0)
            {
                return Ok(InterNationaTrips);
            }
            else
            {
                return NotFound("No International Trips found");
            }
        }

        /// <summary>Returns the departure times of a trip schedule as <c>HH:mm</c> strings.</summary>
        /// <param name="tripTimeId">Id of the <c>TripTimes</c> row (columns Time1..Time7; empty columns are skipped).</param>
        /// <returns><c>200 OK</c> with the list of times, or <c>404</c> ("No Trip Times Found").</returns>
        [HttpGet("GetAllTripTimes/{tripTimeId}")]
        public async Task<ActionResult<IEnumerable<string>>> GetAllTripTimes(short tripTimeId)
        {
            var tripTimesList = await TripTimesBLL.GetAllTripTimes(tripTimeId);
            if (tripTimesList.Count == 0)
                return NotFound("No Trip Times Found");

            // دمج كل الأعمدة Time1..Time7 في قائمة واحدة
            var times = tripTimesList
                .SelectMany(tt => new List<TimeSpan?> { tt.Time1, tt.Time2, tt.Time3, tt.Time4, tt.Time5, tt.Time6, tt.Time7 })
                .Where(t => t.HasValue) // نتجاهل الفراغات
                .Select(t => t.Value.ToString(@"hh\:mm")) // تحويل للـ "HH:mm"
                .ToList();

            return Ok(times);
        }

        /// <summary>Resolves a trip id from its unique name.</summary>
        /// <param name="TripName">Trip name (route parameter).</param>
        /// <returns><c>200 OK</c> with the id; <c>400</c> when the name is empty or no trip matches (id 0).</returns>
        [HttpGet("GetTripName/{TripName}", Name = "GetTripNameByID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<int>> GetTripIdByName(string TripName)
        {
            if (string.IsNullOrWhiteSpace(TripName))
            {
                return BadRequest("Trip Name Cannot Be empty");
            }

            int Trip = 0;
            Trip = await TripBLL.GetTripIDByName(TripName);
            if (Trip != 0)
            {
                return Ok(Trip);
            }
            else if (Trip == 0)
            {
                return BadRequest("Trip Equal 0");
            }
            else
            {
                return NotFound("No Trip Found");
            }
        }

        /// <summary>Calculates the total price for a trip and passenger mix.</summary>
        /// <param name="calculateTotal">Trip name and the adult, child and disabled passenger counts.</param>
        /// <returns><c>200 OK</c> with the amount: adults and disabled pay the full price, children pay 50%. <c>400</c> when all counts are zero and the name is empty.</returns>
        /// <exception cref="System.ArgumentException">Thrown by the service when the trip name does not exist.</exception>
        [HttpPost("GetMoneyAmount", Name = "GetMoneyAmount")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetTotalTripAmount([FromBody] CalculateTotalTripAmount calculateTotal)
        {
            if (calculateTotal.childCount <= 0 && calculateTotal.adultCount <= 0 && calculateTotal.disabledCount <= 0 && calculateTotal.tripName == "")
            {
                return BadRequest("No Content");
            }
            decimal totalTripAmount = await _bookingBLL.CalculateTotalAmount(calculateTotal.tripName, calculateTotal.adultCount, calculateTotal.childCount, calculateTotal.disabledCount);
            return Ok(totalTripAmount);
        }

        /// <summary>Returns the detailed trip record for a trip name (Admin only).</summary>
        /// <param name="TripName">Trip name (route parameter).</param>
        /// <returns><c>200 OK</c> with a <c>TripDTO</c>; <c>401/403</c> for non-admin callers; <c>404</c> ("No trip found").</returns>
        [Authorize(Roles = "Admin")]
        [HttpGet("GetTripDTOByName/{TripName}", Name = "GetTripDTOByName")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TripDTO>> GetTripDTOByName(string TripName)
        {
            TripDTO trip = await TripBLL.GetTripDTOByName(TripName);

            if (trip != null)
            {
                var dto = new TripDTO
                {
                    TripID = trip.TripID,
                    IsInternational = trip.IsInternational,
                    TripDate = trip.TripDate,
                    DepartureTime = trip.DepartureTime,
                    ArrivalTime = trip.ArrivalTime,
                    Price = trip.Price,
                    AvailableSeats = trip.AvailableSeats,
                    Status = trip.Status,
                    Route = trip.Route,
                    Bus = trip.Bus,
                    TripName = trip.TripName,
                    Class = trip.Class,
                    CreatedByUser = trip.CreatedByUser,
                };

                return Ok(dto);
            }
            else
            {
                return NotFound("No trip found");
            }
        }
        #endregion


        #region Book Endpoints
        /// <summary>Creates a booking with its tickets and payment in one database transaction.</summary>
        /// <param name="data">Complete booking payload: <c>Booking</c>, <c>Tickets</c> and <c>Payments</c>.</param>
        /// <returns><c>201 Created</c> on success; <c>400 Bad Request</c> if the payload is incomplete or the transaction failed (for example not enough available seats).</returns>
        /// <remarks>The booking's <c>CustomerID</c> is overwritten with the id from the JWT. The current implementation returns an empty <c>BookingResponseDTO</c>.</remarks>
        [Authorize]
        [HttpPost("BookFromClient", Name = "BookFromClient")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<BookingResponseDTO>> BookFromClient([FromBody] CompleteBookingDTO data)
        {
            if (data == null || data.Booking == null || data.Tickets == null)
                return BadRequest("Booking data is invalid");

            int customerId = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
            data.Booking.CustomerID = customerId;

            bool result = await _bookingBLL.SaveCompleteAsync(data.Booking, data.Tickets, data.Payments);

            if (result)
                return Created("", new BookingResponseDTO { });

            return BadRequest("Error while saving booking");
        }

        /// <summary>Lists the authenticated customer's bookings.</summary>
        /// <returns><c>200 OK</c> with <c>BooksDTO</c> items; <c>400</c> for an invalid token; <c>404</c> when there are no bookings.</returns>
        [Authorize]
        [HttpGet("GetAllBooksForCustomer", Name = "GetAllBooks")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<BooksDTO>>> GetAllBooksForCustomer()
        {
            var customerIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(customerIdClaim) || !int.TryParse(customerIdClaim, out int customerId) || customerId < 1)
            {
                return BadRequest("Invalid token.");
            }

            List<BooksDTO> books = await _bookingBLL.GetAllBooksDTOForCustomer(customerId);
            if (books.Count > 0)
                return Ok(books);

            return NotFound("No trips found");
        }

        /// <summary>Lists the tickets of one booking owned by the authenticated customer.</summary>
        /// <param name="bookingId">Booking id (route parameter).</param>
        /// <returns><c>200 OK</c> with the tickets (the body items are <c>TicketsDTO</c>); <c>403</c> if the booking belongs to another customer; <c>404</c> when there are no tickets.</returns>
        [Authorize]
        [HttpGet("GetTicketsForBooking/{bookingId}", Name = "GetAllTickets")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<BooksDTO>>> GetTicketsForBooking(int bookingId)
        {
            // 1- جلب الـ CustomerId من الـ JWT
            var customerIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(customerIdClaim) || !int.TryParse(customerIdClaim, out int customerId) || customerId < 1)
                return BadRequest("Invalid token.");

            // 2- تحقق أن هذا الحجز يخص المستخدم الحالي
            bool isOwner = await _bookingBLL.IsBookingOwnedByCustomer(bookingId, customerId);
            if (!isOwner)
                return Forbid();

            // 3- جلب التذاكر إذا كانت ملكاً للمستخدم
            List<TicketsDTO> tickets = await TicketsBLL.GetTicketByBookingId(bookingId);
            if (tickets == null || tickets.Count == 0)
                return NotFound("No tickets found for this booking.");

            return Ok(tickets);
        }

        /// <summary>Returns the seat numbers already booked on a trip.</summary>
        /// <param name="tripId">Trip id (route parameter).</param>
        /// <returns><c>200 OK</c> with seat numbers, or <c>404</c> when no seat is booked.</returns>
        [HttpGet("GetBookedSeats/{tripId}", Name = "GetBookedSeats")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<byte>>> GetBookedSeats(int tripId)
        {
            List<byte> BookedSeats = await TicketsBLL.AllBookedSeats(tripId);
            if (BookedSeats.Count > 0)
            {
                return Ok(BookedSeats);
            }
            else
            {
                return NotFound("No Booked Seats found");
            }
        }
        #endregion


        #region Countries Endpoints
        /// <summary>Lists the countries available for customer registration.</summary>
        /// <returns><c>200 OK</c> with a list of <c>CustomersCountries</c>.</returns>
        [HttpGet("GetCountries", Name = "GetCountries")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCountries()
        {
            var countries = await CustomerCountriesBLL.GetCountries();

            return Ok(countries);
        }

        /// <summary>Returns a country name by its id.</summary>
        /// <param name="countryId">Country id (route parameter).</param>
        /// <returns><c>200 OK</c> with the name (null when not found).</returns>
        [HttpGet("GetCountrNameById/{countryId}", Name = "GetCountrNameById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCountrNameById(short countryId)
        {
            var CountryId = await CustomerCountriesBLL.GetCountryNameById(countryId);

            return Ok(CountryId);
        } 
        #endregion
    }
}
