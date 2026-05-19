
using ECommerceManagement.Entity.Product;
using ECommerceManagement.Model_DTO;

namespace ECommerceManagement.Service.Products
{
    public interface IProductService
    {
        Task<Product> AddProductWithImage(ProductCreateUpdateDto productDto);
        Task<bool>DeleteProductWithImage(long id);
         Task<Product> UpdateProductWithImage(long id, ProductCreateUpdateDto productDto);
        //Task<Product> GetProductById(long id);
        //Task<IEnumerable<Product>> GetAllProducts(int page = 1, int pageSize = 10

        Task<ProductDto?> GetProductById(long id);
        Task<IEnumerable<ProductDto>> GetAllProducts(int page = 1, int pageSize = 10);
        Task<PageResult<ProductDto>> GetPagedProducts(int page = 1, int pageSize = 10);
    }
}
