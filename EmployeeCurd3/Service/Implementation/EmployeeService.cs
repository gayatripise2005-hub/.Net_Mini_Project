using EmployeeCurd3.Entity;
using EmployeeCurd3.Repository.Definition;
using EmployeeCurd3.Service.Definition;

namespace EmployeeCurd3.Service.Implementation
{
    public class EmployeeService: IEmployeeService
    {
        private readonly IEmployeeRepository _repository;

        public EmployeeService(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Employee>> GetAll()
        {
            return await _repository.GetAll();
        }

        public async Task<Employee> GetById(int id)
        {
            return await _repository.GetById(id);
        }

        public async Task<Employee> Add(Employee employee)
        {
            return await _repository.Add(employee);
        }

        public async Task<Employee> Update(Employee employee)
        {
            return await _repository.Update(employee);
        }

        public async Task<bool> Delete(int id)
        {
            return await _repository.Delete(id);
        }
    }
}
