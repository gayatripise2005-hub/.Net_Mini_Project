using CustomerManagementCrud6.Data;
using CustomerManagementCrud6.Entity;
using CustomerManagementCrud6.Repository.Definition;
using Microsoft.EntityFrameworkCore;

namespace CustomerManagementCrud6.Repository.Implementation
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly ApplicationDbContext _context;
        public CustomerRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<Customer>> GetAllAsync(int page = 1, int pageSize = 10)
        {
            return await _context.Customers
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
        public async Task<Customer> GetById(int id)
        {
            return await _context.Customers.FirstOrDefaultAsync(c => c.Id == id);
        }
        public async Task<Customer> Add(Customer customer)
        {
           await _context.Customers.AddAsync(customer);
            await SaveAndChangesAsync();
            return customer;
        }
        public async Task<Customer> Update(Customer customer)
        {
           _context.Customers.Update(customer);
            await SaveAndChangesAsync();
            return customer;
        }
        public async Task<bool> Delete(Customer customer)
        {
            _context.Customers.Remove(customer);
            return await SaveAndChangesAsync();
        }
        public async Task<bool> SaveAndChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
