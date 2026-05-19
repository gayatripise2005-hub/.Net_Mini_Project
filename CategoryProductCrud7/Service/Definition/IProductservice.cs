using CategoryProductCrud7.Entity.Model;

namespace CategoryProductCrud7.Service.Definition
{
    public interface IProductservice
    {
        Task<List<Product>> GetAllAsync
            (int page = 1, int pageSize = 10);

        Task<Product> GetById(int id);

        Task<Product> Add(Product product);

        Task<Product> Update(Product product);

        Task<bool> Delete(Product product);
    }
}
