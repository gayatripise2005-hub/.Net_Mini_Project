using ProductCrud2.Entity;
using ProductCrudAPl2.Repository.Definition;
using ProductCrudAPl2.Service.Definition;

namespace ProductCrudAPl2.Service.Implementation
{
    public class ProductService:IProductService
    {
        private readonly IProductRepository _repository;
        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public Task<Product> Add(Product product)
        {
            return _repository.Add(product);
        }

        public async Task<bool> Delete(int id)
        {
            return await _repository.Delete(id);
        }

        public async Task<List<Product>> GetAll()
        {
            return await _repository.GetAll();
        }

        public async Task<Product> GetById(int id)
        {
            return await _repository.GetById(id);
        }

        public Task<Product> Update(Product product)
        {
            return _repository.Update(product);
        }
    }
}
