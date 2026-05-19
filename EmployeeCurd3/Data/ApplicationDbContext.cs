using EmployeeCurd3.Entity;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace EmployeeCurd3.Data
{
    public class ApplicationDbContext :DbContext
    {
        public ApplicationDbContext
           (DbContextOptions<ApplicationDbContext> options)
           : base(options)
        {

        }

        public DbSet<Employee> Employees { get; set; }

    }
}
