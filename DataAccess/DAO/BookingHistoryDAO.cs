using BusinessObjects.Entities;
using DataAccess.Context;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.DAO
{
    public class BookingHistoryDAO
    {
        private static BookingHistoryDAO? instance;
        private static readonly object locker = new();

        public static BookingHistoryDAO Instance
        {
            get { lock (locker) return instance ??= new BookingHistoryDAO(); }
        }

        private BookingHistoryDAO() { }

        public async Task<List<BookingReservation>> GetHistoryByCustomerIdAsync(int customerId)
        {
            using var ctx = new FUMiniHotelContext();

            return await ctx.BookingReservations
                .Include(b => b.BookingDetails)
                    .ThenInclude(d => d.Room)
                .Where(b => b.CustomerId == customerId)
                .OrderByDescending(b => b.BookingDate)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
