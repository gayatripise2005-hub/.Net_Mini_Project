using ECommerceManagement.Entity.Product;
using Microsoft.EntityFrameworkCore;

namespace ECommerceManagement.Data
{
    public class ApplicationDbContext :DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        
        public DbSet<Product> Products { get; set; }

        public DbSet<ProductImage> ProductImages { get; set; }

    }
}
