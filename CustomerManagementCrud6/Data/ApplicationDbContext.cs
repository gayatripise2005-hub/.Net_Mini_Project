using CustomerManagementCrud6.Entity;
using Microsoft.EntityFrameworkCore;

namespace CustomerManagementCrud6.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Customer> Customers { get; set; }
    }
}
