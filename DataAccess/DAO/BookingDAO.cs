using BusinessObjects.Entities;
using DataAccess.Context;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.DAO
{
    public class BookingDAO
    {
        private static BookingDAO? instance;
        private static readonly object locker = new();

        public static BookingDAO Instance
        {
            get
            {
                lock (locker)
                {
                    return instance ??= new BookingDAO();
                }
            }
        }

        public async Task<List<BookingReservation>> GetAllAsync()
        {
            using var ctx = new FUMiniHotelContext();
            return await ctx.BookingReservations
                .Include(b => b.Customer)
                .Include(b => b.BookingDetails)
                    .ThenInclude(d => d.Room)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task AddAsync(BookingReservation booking, BookingDetail detail)
        {
            using var ctx = new FUMiniHotelContext();

            booking.BookingDate = DateOnly.FromDateTime(DateTime.Now);
            booking.BookingStatus = 1;

            ctx.BookingReservations.Add(booking);
            await ctx.SaveChangesAsync();

            detail.BookingReservationId = booking.BookingReservationId;
            ctx.BookingDetails.Add(detail);
            await ctx.SaveChangesAsync();
        }

        public async Task UpdateAsync(BookingReservation booking, BookingDetail detail)
        {
            using var ctx = new FUMiniHotelContext();

            ctx.BookingReservations.Update(booking);
            ctx.BookingDetails.Update(detail);
            await ctx.SaveChangesAsync();
        }

        public async Task CancelAsync(int id)
        {
            using var ctx = new FUMiniHotelContext();
            var entity = await ctx.BookingReservations.FindAsync(id);
            if (entity != null)
            {
                entity.BookingStatus = 0; // canceled
                await ctx.SaveChangesAsync();
            }
        }
    }
}
