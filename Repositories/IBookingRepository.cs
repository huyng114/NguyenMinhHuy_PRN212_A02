using BusinessObjects.Entities;

namespace Repositories
{
    public interface IBookingRepository
    {
        Task<List<BookingReservation>> GetAllAsync();
        Task AddAsync(BookingReservation booking, BookingDetail detail);
        Task UpdateAsync(BookingReservation booking, BookingDetail detail);
        Task CancelAsync(int id);
    }
}
