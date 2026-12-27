using System.Data;
using System.Threading.Tasks;
using DataLayer;
using ModelsLayer;
using ModelsLayer.Api_DTO_S;

namespace BussinessLayer
{
    public class TicketsBLL
    {
        // Get All Tickets (DataTable)
        public static async Task<DataTable> GetAllTickets()
        {
            return await TicketsDLL.GetAllTickets();
        }

        // Get Ticket By ID
        public Task<Tickets?> GetTicketByID(int ticketID)
        {
            return TicketsDLL.GetTicketByID(ticketID);
        }

        /// <summary>Gets the tickets of a booking as DTOs.</summary>
        /// <param name="bookingId">Booking id.</param>
        /// <returns>List of <c>TicketsDTO</c>.</returns>
        public static Task<List<TicketsDTO>> GetTicketByBookingId(int bookingId)
        {
            return TicketsDLL.GetTicketByBookingId(bookingId);
        }


        public static async Task<bool> SaveTicketsAsync(int bookingId, int tripId, List<Tickets> tickets)
        {
            return await TicketsDLL.SaveTicketsAsync(bookingId, tripId, tickets);
        }

        /// <summary>Business wrapper returning the booked seat numbers of a trip.</summary>
        /// <param name="tripId">Trip id.</param>
        /// <returns>Seat numbers (see <c>TicketsDLL.AllBookedSeats</c>).</returns>
        public static async Task<List<byte>> AllBookedSeats(int tripId) => await TicketsDLL.AllBookedSeats(tripId);
        

    }
}
