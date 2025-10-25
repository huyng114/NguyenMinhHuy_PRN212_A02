using BusinessObjects.Entities;
using DataAccess.Context;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.DAO
{
    public class RoomDAO
    {
        private static RoomDAO? instance;
        private static readonly object locker = new();

        public static RoomDAO Instance
        {
            get { lock (locker) { return instance ??= new RoomDAO(); } }
        }

        public async Task<List<RoomInformation>> GetAllAsync()
        {
            using var ctx = new FUMiniHotelContext();
            return await ctx.RoomInformations.AsNoTracking().ToListAsync();
        }

        public async Task<List<RoomType>> GetTypesAsync()
        {
            using var ctx = new FUMiniHotelContext();
            return await ctx.RoomTypes.AsNoTracking().ToListAsync();
        }

        public async Task AddAsync(RoomInformation r)
        {
            using var ctx = new FUMiniHotelContext();
            ctx.RoomInformations.Add(r);
            await ctx.SaveChangesAsync();
        }

        public async Task UpdateAsync(RoomInformation r)
        {
            using var ctx = new FUMiniHotelContext();
            ctx.RoomInformations.Update(r);
            await ctx.SaveChangesAsync();
        }

        // Nếu phòng đã có booking thì chỉ "vô hiệu hóa" (RoomStatus = 2), không xóa
        public async Task<bool> SafeDeleteAsync(int roomId)
        {
            using var ctx = new FUMiniHotelContext();
            bool hasBooking = await ctx.BookingDetails.AnyAsync(b => b.RoomId== roomId);
            var room = await ctx.RoomInformations.FindAsync(roomId);
            if (room == null) return false;

            if (hasBooking)
            {
                room.RoomStatus = 2;
                await ctx.SaveChangesAsync();
                return false;
            }
            else
            {
                ctx.RoomInformations.Remove(room);
                await ctx.SaveChangesAsync();
                return true;
            }
        }
    }
}
