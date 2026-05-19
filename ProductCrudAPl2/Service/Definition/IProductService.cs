using ProductCrud2.Entity;

namespace ProductCrudAPl2.Service.Definition
{
    public interface IProductService
    {
        Task<List<Product>> GetAll();
        Task<Product> GetById(int id);
        Task<Product> Add(Product product);
        Task<Product> Update(Product product);
        Task<bool> Delete(int id);
    }
}
