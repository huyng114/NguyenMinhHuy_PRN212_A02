using BusinessObjects;
using BusinessObjects.Entities;

namespace Services
{
    public interface ICustomerService
    {
        Task<List<Customer>> GetAllAsync(string? keyword = null);
        Task<Customer?> GetByIdAsync(int id);
        Task UpdateProfileAsync(Customer c);
        Task AddAsync(Customer c);
        Task UpdateAsync(Customer c);
        Task DeleteAsync(int id);
        Task<Customer?> LoginAsync(string email, string password);
    }
}
