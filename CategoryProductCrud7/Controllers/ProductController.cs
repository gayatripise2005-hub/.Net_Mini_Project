using CategoryProductCrud7.Entity.Model;
using CategoryProductCrud7.Service.Definition;
using CategoryProductCrud7.Service.Implementation;
using Microsoft.AspNetCore.Mvc;

namespace CategoryProductCrud7.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductservice _service;

        public ProductController(IProductservice service)
        {
            _service = service;
        }

      

        [HttpGet]
        public async Task<IActionResult> GetAllProducts(
            int page = 1,
            int pageSize = 10)
        {
            try
            {
                var products = await _service
                    .GetAllAsync(page, pageSize);

                return Ok(products);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

      

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            try
            {
                var product = await _service.GetById(id);

                if (product == null)
                {
                    return NotFound("Product not found");
                }

                return Ok(product);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

      

        [HttpPost]
        public async Task<IActionResult> AddProduct
            (Product product)
        {
            try
            {
                if (product == null)
                {
                    return BadRequest
                        ("Product data is invalid");
                }

                var result = await _service.Add(product);

                return CreatedAtAction(
                    nameof(GetProductById),
                    new { id = result.Id },
                    result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct
            (int id, Product product)
        {
            try
            {
                if (id != product.Id)
                {
                    return BadRequest
                        ("Product ID mismatch");
                }

                var existingProduct =
                    await _service.GetById(id);

                if (existingProduct == null)
                {
                    return NotFound
                        ("Product not found");
                }

                var updatedProduct =
                    await _service.Update(product);

                return Ok(updatedProduct);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct
            (int id)
        {
            try
            {
                var product = await _service
                    .GetById(id);

                if (product == null)
                {
                    return NotFound
                        ("Product not found");
                }

                var isDeleted =
                    await _service.Delete(product);

                if (!isDeleted)
                {
                    return BadRequest
                        ("Unable to delete product");
                }

                return Ok
                    ("Product deleted successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}