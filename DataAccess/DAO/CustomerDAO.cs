using BusinessObjects.Entities;
using DataAccess.Context;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.DAO
{
    public class CustomerDAO
    {
        private static CustomerDAO? instance;
        private static readonly object locker = new();

        public static CustomerDAO Instance
        {
            get { lock (locker) { return instance ??= new CustomerDAO(); } }
        }

        public async Task<List<Customer>> GetAllAsync()
        {
            using var ctx = new FUMiniHotelContext();
            return await ctx.Customers.AsNoTracking().ToListAsync();
        }

        public async Task<Customer?> GetByIdAsync(int id)
        {
            using var ctx = new FUMiniHotelContext();
            return await ctx.Customers.FindAsync(id);
        }

        public async Task AddAsync(Customer c)
        {
            using var ctx = new FUMiniHotelContext();
            ctx.Customers.Add(c);
            await ctx.SaveChangesAsync();
        }

        public async Task UpdateAsync(Customer c)
        {
            using var ctx = new FUMiniHotelContext();
            ctx.Customers.Update(c);
            await ctx.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            using var ctx = new FUMiniHotelContext();
            var entity = await ctx.Customers.FindAsync(id);
            if (entity != null)
            {
                ctx.Customers.Remove(entity);
                await ctx.SaveChangesAsync();
            }
        }

        public async Task<Customer?> LoginAsync(string email, string password)
        {
            using var ctx = new FUMiniHotelContext();
            return await ctx.Customers.FirstOrDefaultAsync(x => x.EmailAddress == email && x.Password == password);
        }

        public async Task UpdateProfileAsync(Customer c)
        {
            using var ctx = new FUMiniHotelContext();
            ctx.Customers.Update(c);
            await ctx.SaveChangesAsync();
        }

    }
}
