using CategoryProductCrud7.Entity.Model;
using CategoryProductCrud7.Service.Definition;
using Microsoft.AspNetCore.Mvc;

namespace CategoryProductCrud7.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _service;

        public CategoryController(ICategoryService service)
        {
            _service = service;
        }

       

        [HttpGet]
        public async Task<IActionResult> GetAllCategory(
            int page = 1,
            int pageSize = 10)
        {
            try
            {
                var categories = await _service
                    .GetAllAsync(page, pageSize);

                return Ok(categories);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            try
            {
                var category = await _service.GetById(id);

                if (category == null)
                {
                    return NotFound("Category not found");
                }

                return Ok(category);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        

        [HttpPost]
        public async Task<IActionResult> AddCategory
            (Category category)
        {
            try
            {
                if (category == null)
                {
                    return BadRequest
                        ("Category data is invalid");
                }

                var result = await _service.Add(category);

                return CreatedAtAction(
                    nameof(GetCategoryById),
                    new { id = result.Id },
                    result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

       

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory
            (int id, Category category)
        {
            try
            {
                if (id != category.Id)
                {
                    return BadRequest
                        ("Category ID mismatch");
                }

                var existingCategory =
                    await _service.GetById(id);

                if (existingCategory == null)
                {
                    return NotFound
                        ("Category not found");
                }

                var updatedCategory =
                    await _service.Update(category);

                return Ok(updatedCategory);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

       

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory
            (int id)
        {
            try
            {
                var category = await _service
                    .GetById(id);

                if (category == null)
                {
                    return NotFound
                        ("Category not found");
                }

                var isDeleted =
                    await _service.Delete(category);

                if (!isDeleted)
                {
                    return BadRequest
                        ("Unable to delete category");
                }

                return Ok
                    ("Category deleted successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}