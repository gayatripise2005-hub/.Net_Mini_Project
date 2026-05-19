using Microsoft.EntityFrameworkCore;
using ProductCrud2.Entity;
//using ProductCrudAPl2.Data;
using ProductCrudAPl2.Repository.Definition;

namespace ProductCrudAPl2.Repository.Implementation
{
    public class ProductRepository: IProductRepository
    {
        private readonly ApplicationDbContext _context;

        public ProductRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Product> Add(Product product)
        {
            var entity = await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
            return entity.Entity;
        }

        public async Task<bool> Delete(int id)
        {
            var obj = await _context.Products.FirstOrDefaultAsync(x => x.Id == id);
            _context.Products.Remove(obj);
            return await SaveAndChangesAsync();
        }

        public async Task<List<Product>> GetAll()
        {
           return await _context.Products.ToListAsync();
        }

        public Task<Product> GetById(int id)
        {
            return _context.Products.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<bool> SaveAndChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<Product> Update(Product product)
        {
           var existing = await _context.Products.FirstOrDefaultAsync(x => x.Id == product.Id);
            
            if(existing == null)
                return null;

            existing.Name = product.Name;
            existing.Price = product.Price;
            existing.Description = product.Description;

            await _context.SaveChangesAsync();
            return existing;

        }
    }
}
