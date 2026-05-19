using BookManagementCrud5.Entity;
using Microsoft.EntityFrameworkCore;

namespace BookManagementCrud5.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
           DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<Book> Book { get; set; }
    }
}
