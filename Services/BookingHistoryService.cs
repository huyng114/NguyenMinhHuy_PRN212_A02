using BusinessObjects.Entities;
using Repositories;

namespace Services
{
    public class BookingHistoryService : IBookingHistoryService
    {
        private readonly IBookingHistoryRepository repo = new BookingHistoryRepository();

        public Task<List<BookingReservation>> GetHistoryByCustomerIdAsync(int customerId)
            => repo.GetHistoryByCustomerIdAsync(customerId);
    }

    public interface IBookingHistoryService
    {
        Task<List<BookingReservation>> GetHistoryByCustomerIdAsync(int customerId);
    }
}
