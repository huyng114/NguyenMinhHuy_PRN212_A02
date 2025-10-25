using BusinessObjects.Entities;
using DataAccess.DAO;

namespace Repositories
{
    public class BookingHistoryRepository : IBookingHistoryRepository
    {
        public Task<List<BookingReservation>> GetHistoryByCustomerIdAsync(int customerId)
            => BookingHistoryDAO.Instance.GetHistoryByCustomerIdAsync(customerId);
    }

    public interface IBookingHistoryRepository
    {
        Task<List<BookingReservation>> GetHistoryByCustomerIdAsync(int customerId);
    }
}
