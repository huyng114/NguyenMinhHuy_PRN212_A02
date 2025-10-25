using BusinessObjects.Entities;

namespace Services
{
    public interface IBookingService
    {
        Task<List<BookingReservation>> GetAllAsync();
        Task AddAsync(BookingReservation booking, BookingDetail detail);
        Task UpdateAsync(BookingReservation booking, BookingDetail detail);
        Task CancelAsync(int id);
    }
}
