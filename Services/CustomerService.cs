using BusinessObjects;
using BusinessObjects.Entities;
using Repositories;

namespace Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository repo;
        public CustomerService(ICustomerRepository repo)
        {
            this.repo = repo;
        }
        public CustomerService() : this(new CustomerRepository()) { }

        public async Task<List<Customer>> GetAllAsync(string? keyword = null)
        {
            var list = await repo.GetAllAsync();
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.ToLower().Trim();
                list = list.Where(c =>
                    (c.CustomerFullName ?? "").ToLower().Contains(keyword) ||
                    (c.EmailAddress ?? "").ToLower().Contains(keyword) ||
                    (c.Telephone ?? "").ToLower().Contains(keyword)
                ).ToList();
            }
            return list.OrderByDescending(x => x.CustomerId).ToList();
        }

        public Task AddAsync(Customer c) => repo.AddAsync(c);
        public Task DeleteAsync(int id) => repo.DeleteAsync(id);
        public Task<Customer?> GetByIdAsync(int id) => repo.GetByIdAsync(id);
        public Task UpdateProfileAsync(Customer c) => repo.UpdateProfileAsync(c);
        public Task<Customer?> LoginAsync(string email, string password) => repo.LoginAsync(email, password);
        public Task UpdateAsync(Customer c) => repo.UpdateAsync(c);
    }
}
