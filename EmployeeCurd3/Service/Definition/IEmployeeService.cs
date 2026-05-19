using EmployeeCurd3.Entity;

namespace EmployeeCurd3.Service.Definition
{
    public interface IEmployeeService
    {
        Task<List<Employee>> GetAll();

        Task<Employee> GetById(int id);

        Task<Employee> Add(Employee employee);

        Task<Employee> Update(Employee employee);

        Task<bool> Delete(int id);
    }
}
