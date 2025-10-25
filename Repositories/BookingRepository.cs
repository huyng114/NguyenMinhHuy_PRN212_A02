using BusinessObjects.Entities;
using DataAccess.DAO;

namespace Repositories
{
    public class BookingRepository : IBookingRepository
    {
        public Task<List<BookingReservation>> GetAllAsync() => BookingDAO.Instance.GetAllAsync();
        public Task AddAsync(BookingReservation booking, BookingDetail detail) => BookingDAO.Instance.AddAsync(booking, detail);
        public Task UpdateAsync(BookingReservation booking, BookingDetail detail) => BookingDAO.Instance.UpdateAsync(booking, detail);
        public Task CancelAsync(int id) => BookingDAO.Instance.CancelAsync(id);
    }
}
