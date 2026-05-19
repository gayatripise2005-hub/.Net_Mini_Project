using EmployeeCurd3.Entity;

namespace EmployeeCurd3.Repository.Definition
{
    public interface IEmployeeRepository
    {
        Task<List<Employee>> GetAll();

        Task<Employee> GetById(int id);

        Task<Employee> Add(Employee employee);

        Task<Employee> Update(Employee employee);

        Task<bool> Delete(int id);

        Task<bool> SaveAndChangesAsync();
    }
}
