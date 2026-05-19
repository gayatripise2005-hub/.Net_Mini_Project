using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductCrud2.Entity;
using ProductCrudAPl2.Service.Definition;

namespace ProductCrud2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _service;
        public ProductController(IProductService service)
        {
            _service = service;
        }

        [HttpPost]

        public async Task<IActionResult> CreateProduct([FromBody] Product p)
        {
            if (p == null)
            {
                return BadRequest("invalid Request");
            }
            var ob = await _service.Add(p);
            return Ok(new
            {
                Data = p,
                Message = "Data SuccessFull Added"
            });
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _service.GetAll();
            return Ok(data);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudentById(int id)
        {
            var data = await _service.GetById(id);
            if (data == null)
            {
                return NotFound("Data Not Found");
            }
            return Ok(data);

        }

        [HttpPut]
        public async Task<IActionResult> UpdateStudent([FromBody] Product p)
        {
            if (p == null)
            {
                return BadRequest("invalid Request");
            }
            var ob = await _service.Update(p);
            if (ob == null)
            {
                return NotFound("Data Not Found");
            }
            return Ok(new
            {
                Data = p,
                Message = "Data SuccessFull Updated"
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePeoduct(int id)
        {
            var result = await _service.Delete(id);


            if(!result)
                return NotFound("Data Not Found");

            return Ok("data deleted succesfully");
        }
            
    }
}
