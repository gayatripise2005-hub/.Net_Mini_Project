using CustomerManagementCrud6.Entity;
using CustomerManagementCrud6.Repository.Definition;
using CustomerManagementCrud6.Service.Definition;

namespace CustomerManagementCrud6.Service.Implementation
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _Repository;
        
        public CustomerService(ICustomerRepository repository)
        {
            _Repository = repository;
        }

        public async Task<Customer> Add(Customer customer)
        {
          
            if(customer == null) 
                throw new ArgumentNullException(nameof(customer));

            return await _Repository.Add(customer);
        }

        public async Task<bool> Delete(Customer customer)
        {
            return await _Repository.Delete(customer);
        }

        public async Task<List<Customer>> GetAllAsync(int page = 1, int pageSize = 10)
        {
            return await _Repository.GetAllAsync(page, pageSize);
        }

        public async Task<Customer> GetById(int id)
        {
            return await _Repository.GetById(id);
        }

        public async Task<Customer> Update(Customer customer)
        {
            if (_Repository == null)
            {
                throw new ArgumentNullException(nameof(_Repository));
            }
            return await _Repository.Update(customer);
        }
    }
}
