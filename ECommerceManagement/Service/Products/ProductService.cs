using ECommerceManagement.Entity.Product;
using ECommerceManagement.Helper;
using ECommerceManagement.Model_DTO;
using ProductManagment.Repositories.Defination;

namespace ECommerceManagement.Service.Products
{
    public class ProductService : IProductService
    {
        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<ProductImage> _imageRepository;


        public ProductService(IRepository<Product> productRepository, IRepository<ProductImage> imageRepository)
        {
            _productRepository = productRepository;
            _imageRepository = imageRepository;
        }


        public async Task<Product> AddProductWithImage(ProductCreateUpdateDto dto)
        {
            var product = new Product
            {
                Name = dto.Name,
                Price = dto.Price,
                CategoryName = dto.CategoryName,
                Active = true,
                IsDeleted = false
            };
            var savedProduct = await _productRepository.AddAsync(product);
            if (dto.Images != null && dto.Images.Any())
            {
                foreach (var file in dto.Images)
                {
                    var result = ImageHelper.SaveImages(file);

                    if (!string.IsNullOrEmpty(result.path))
                    {
                        var image = new ProductImage
                        {
                            ImagePath = result.path,
                            productId = savedProduct.Id
                        };
                        await _imageRepository.AddAsync(image);
                    }
                }
            }
            return savedProduct;
        }


        public async Task<Product?> UpdateProductWithImage(long id, ProductCreateUpdateDto dto)
        {
            var product = await _productRepository.GetByIdAsync(id, p => p.Images);

            if (product == null)
                return null;



            if (product.Images != null && product.Images.Any())
            {
                foreach (var image in product.Images)
                {
                    ImageHelper.DeleteImage(image.ImagePath);
                    await _imageRepository.DeleteAsync(image);
                }
            }

            if (dto.Images != null && dto.Images.Any())
            {
                foreach (var file in dto.Images)
                {
                    var result = ImageHelper.SaveImages(file);
                    if (!string.IsNullOrEmpty(result.path))
                    {
                        var image = new ProductImage
                        {
                            ImagePath = result.path,
                            productId = product.Id
                        };
                        await _imageRepository.AddAsync(image);
                    }
                }
            }


            product.Name = dto.Name;
            product.CategoryName = dto.CategoryName;
            product.Price = dto.Price;

            await _productRepository.UpdateAsync(product);

            return product;
        }


        public async Task<bool> DeleteProductWithImage(long id)
        {
            var product = await _productRepository.GetByIdAsync(id, p => p.Images);
            if (product == null)
                return false;

            product.Active = false;
            product.IsDeleted = true;

           if (product.Images!=null)
            {
                foreach(var img in product.Images)
                {
                    img.IsDeleted= true;
                }
            }

            await _productRepository.UpdateAsync(product);
            return true;

        }

        public async Task<ProductDto?> GetProductById(long id)
        {
            var product= await _productRepository.GetByIdAsync(id, p => p.Images);

            if (product == null)
                return null;

            return MapToDto(product);
        }

        public async Task<IEnumerable<ProductDto>> GetAllProducts(int page = 1, int pageSize = 10)
        {
            var products = await _productRepository.GetAllAsync(page, pageSize, p => p.Images);
            return products.Select(p => MapToDto(p));
        }

        public async Task<PageResult<ProductDto>> GetPagedProducts(int page = 1, int pageSize = 10)
        {
            var products = await _productRepository.GetAllAsync(page,
            pageSize, p => p.Images);
            var total = await _productRepository.CountAsync();
            return new PageResult<ProductDto>
            {
                Page = page,
                PageSize = pageSize,
                TotalRecords = total,
                Data = products.Select(p => MapToDto(p))
            };
        }

        private ProductDto MapToDto(Product product)
        {
            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Category = product.CategoryName,
                Price = product.Price,
                Image = product.Images?.Select(i =>
                i.ImagePath).ToList()
            };
        }

    }
}