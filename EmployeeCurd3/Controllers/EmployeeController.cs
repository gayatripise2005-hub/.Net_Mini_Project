using EmployeeCurd3.Entity;
using EmployeeCurd3.Service.Definition;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeCurd3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _service;

        public EmployeeController(IEmployeeService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] Employee e)
        {
            if (e == null)
            {
                return BadRequest("invalid Request");
            }
            var obj = await _service.Add(e);
            return Ok(new
            {
                data = e,
                Message = "Employee created successfully"
            });
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _service.GetAll();
            return Ok(data);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _service.GetById(id);
            if (data == null)
            {
                return NotFound("Employee not found");
            }
            return Ok(data);

        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] Employee e)
        {
            if (e == null)
            {
                return BadRequest("invalid Request");
            }
            var obj = await _service.Update(e);
            if (obj == null)
            {
                return NotFound("Employee not found");
            }
            return Ok(new
            {
                data = e,
                Message = "Employee updated successfully"
            });

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.Delete(id);

            if (!result)
            {
                return NotFound("Employee not found");
            }
            return Ok("Employee deleted successfully");

        }
    }
}