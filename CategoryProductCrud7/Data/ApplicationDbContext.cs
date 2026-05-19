using CategoryProductCrud7.Entity.Model;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace CategoryProductCrud7.Data
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext
          (DbContextOptions<ApplicationDbContext> options)
          : base(options)
        {

        }

        public DbSet<Category> Categories { get; set; }

        public DbSet<Product> Products { get; set; }
    }
}
