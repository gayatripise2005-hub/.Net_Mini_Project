using EmployeeCurd3.Data;
using EmployeeCurd3.Entity;
using EmployeeCurd3.Repository.Definition;
using Microsoft.EntityFrameworkCore;

namespace EmployeeCurd3.Repository.Implementation
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ApplicationDbContext _context;

        public EmployeeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Employee>> GetAll()
        {
            return await _context.Employees.ToListAsync();
        }

        public async Task<Employee> GetById(int id)
        {
            return await _context.Employees.FindAsync(id);
        }

        public async Task<Employee> Add(Employee employee)
        {
            await _context.Employees.AddAsync(employee);

            await SaveAndChangesAsync();

            return employee;
        }

        public async Task<Employee> Update(Employee employee)
        {
            _context.Employees.Update(employee);

            await SaveAndChangesAsync();

            return employee;
        }

        public async Task<bool> Delete(int id)
        {
            var employee = await _context.Employees.FindAsync(id);

            if (employee == null)
            {
                return false;
            }

            _context.Employees.Remove(employee);

            await SaveAndChangesAsync();

            return true;
        }

        public async Task<bool> SaveAndChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }

    }
}
