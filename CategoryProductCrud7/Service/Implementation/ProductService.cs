using CategoryProductCrud7.Entity.Model;
using CategoryProductCrud7.Repository.Definition;
using CategoryProductCrud7.Service.Definition;

namespace CategoryProductCrud7.Service.Implementation
{
    public class ProductService : IProductservice
    {
        private readonly IRepository<Product> _repository;

        public ProductService(IRepository<Product> repository)
        {
            _repository = repository;
        }
        public async Task<List<Product>> GetAllAsync
            (int page = 1, int pageSize = 10)
        {
            return await _repository
                .GetAllAsync(page, pageSize);
        }

        public async Task<Product> GetById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid product ID.");
            return await _repository.GetById(id);
        }
        public async Task<Product> Add(Product product)
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));
            return await _repository.Add(product);
        }
        public async Task<Product> Update(Product product)
        {
            if (product == null || product.Id <= 0)
                throw new ArgumentException("Invalid product.");
            return await _repository.Update(product);
        }
        public async Task<bool> Delete(Product product)
        {
            return await _repository.Delete(product);
        }
    }
}
