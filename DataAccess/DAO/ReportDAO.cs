using BusinessObjects.Entities;
using DataAccess.Context;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.DAO
{
    public class ReportDAO
    {
        private static ReportDAO? instance;
        private static readonly object locker = new();

        public static ReportDAO Instance
        {
            get
            {
                lock (locker)
                {
                    return instance ??= new ReportDAO();
                }
            }
        }

        // 🔹 Dùng DateTime thay vì DateOnly
        public async Task<List<BookingReservation>> GetReportAsync(DateTime start, DateTime end)
        {
            using var ctx = new FUMiniHotelContext();

            // ✅ Chuyển start / end về DateOnly để so sánh cùng kiểu với StartDate, EndDate trong DB
            var startDateOnly = DateOnly.FromDateTime(start);
            var endDateOnly = DateOnly.FromDateTime(end);

            return await ctx.BookingReservations
                .Include(b => b.Customer)
                .Include(b => b.BookingDetails)
                    .ThenInclude(d => d.Room)
                .Where(b => b.BookingDetails.Any(d =>
                    d.StartDate >= startDateOnly &&
                    d.EndDate <= endDateOnly) &&
                    b.BookingStatus == 1)
                .OrderByDescending(b => b.BookingDate)
                .AsNoTracking()
                .ToListAsync();
        }

    }
}
