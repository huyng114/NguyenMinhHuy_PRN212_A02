using BusinessObjects;
using BusinessObjects.Entities;

namespace Repositories
{
    public interface ICustomerRepository
    {
        Task<List<Customer>> GetAllAsync();
        Task<Customer?> GetByIdAsync(int id);
        Task AddAsync(Customer c);
        Task UpdateAsync(Customer c);
        Task DeleteAsync(int id);
        Task<Customer?> LoginAsync(string email, string password);
        Task UpdateProfileAsync(Customer c);
    }
}
