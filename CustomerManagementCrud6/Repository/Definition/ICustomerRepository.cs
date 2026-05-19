using CustomerManagementCrud6.Entity;

namespace CustomerManagementCrud6.Repository.Definition
{
    public interface ICustomerRepository
    {

        Task<List<Customer>> GetAllAsync
            (int page = 1, int pageSize = 10);

        Task<Customer> GetById(int id);

        Task<Customer> Add(Customer customer);

        Task<Customer> Update(Customer customer);

        Task<bool> Delete(Customer customer);

        Task<bool> SaveAndChangesAsync();
    }
}
