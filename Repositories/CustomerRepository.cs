using BusinessObjects;
using BusinessObjects.Entities;
using DataAccess.DAO;

namespace Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        public Task AddAsync(Customer c) => CustomerDAO.Instance.AddAsync(c);
        public Task DeleteAsync(int id) => CustomerDAO.Instance.DeleteAsync(id);
        public Task<List<Customer>> GetAllAsync() => CustomerDAO.Instance.GetAllAsync();
        public Task<Customer?> GetByIdAsync(int id) => CustomerDAO.Instance.GetByIdAsync(id);
        public Task UpdateProfileAsync(Customer c) => CustomerDAO.Instance.UpdateProfileAsync(c);
        public Task<Customer?> LoginAsync(string email, string password) => CustomerDAO.Instance.LoginAsync(email, password);
        public Task UpdateAsync(Customer c) => CustomerDAO.Instance.UpdateAsync(c);
    }
}
