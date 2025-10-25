using BusinessObjects.Entities;
using Repositories;

namespace Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository repo;
        public BookingService(IBookingRepository repo) => this.repo = repo;

        public Task<List<BookingReservation>> GetAllAsync() => repo.GetAllAsync();
        public Task AddAsync(BookingReservation booking, BookingDetail detail) => repo.AddAsync(booking, detail);
        public Task UpdateAsync(BookingReservation booking, BookingDetail detail) => repo.UpdateAsync(booking, detail);
        public Task CancelAsync(int id) => repo.CancelAsync(id);
    }
}
