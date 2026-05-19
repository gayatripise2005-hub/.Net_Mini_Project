using ECommerceManagement.Model_DTO;
using ECommerceManagement.Service.Products;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }


        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromForm] ProductCreateUpdateDto model)
        {
           if (model == null)
                return BadRequest("Invalid request");


            if (string.IsNullOrWhiteSpace(model.Name) || string.IsNullOrWhiteSpace(model.CategoryName))

                return BadRequest("Product name and category are required");

            var product = await _productService.AddProductWithImage(model);
            return Ok(new
            {
                Data = product,
                Message = "Product created successfully"
            });

        }

        [HttpPut("{id}")]

        public async Task<IActionResult> UpdateProduct(long id, [FromForm] ProductCreateUpdateDto model)
        {
            if (model == null)
                return BadRequest("Invalid request");

            if (id <= 0)
                return BadRequest("Invalid product id");

            if (string.IsNullOrWhiteSpace(model.Name) || string.IsNullOrWhiteSpace(model.CategoryName))
                return BadRequest("Product name and category are required");

            var res = await _productService.UpdateProductWithImage(id, model);

            if (res == null)
                return NotFound("Product not found");

            return Ok(new
            {
                data = res,
                Message = "Product Updated Successfully"
            });
        }


        [HttpDelete("{id}")]

        public async Task<IActionResult> Delete(long id)
        {
            if (id <= 0)
                return BadRequest("Invalid product id");

            var res = await _productService.DeleteProductWithImage(id);

            return res ? Ok(new { Message = "Product deleted successfully" }) : NotFound("Product not found");
        }


        [HttpGet("{id}")]

        public async Task<IActionResult> GetProduct(long id)
        {
            if (id <= 0)
                return BadRequest("Invalid id");

            
            var product = await _productService.GetProductById(id);

            if (product == null)
                return NotFound();

            return Ok(product);
        }

        [HttpGet]

        public async Task<IActionResult> GetAll(int pages = 1, int pageSize = 10)
        {
            var product = await _productService.GetAllProducts(pages, pageSize);

            return Ok(product);
        }

        [HttpGet("paged")]

        public async Task<IActionResult> GetAllPaged(int pages = 1, int pageSize = 10)
        {
            var pagedProducts = await _productService.GetAllProducts(pages, pageSize);
            return Ok(pagedProducts);
        }
    }
}