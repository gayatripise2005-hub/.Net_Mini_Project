using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentCrud1.Entity;
using StudentCrud1.Service.Definition;

namespace StudentCurd1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _Service;

        public StudentController(IStudentService service)
        {
            _Service = service;
        }

        [HttpPost]
        public async Task<IActionResult> CreateStudents([FromBody] Student s)
        {
            if (s == null)
            {
                return BadRequest("invalid Request");
            }
            var ob = await _Service.Add(s);
            return Ok(new
            {
                Data = s,
                Message = "Data SuccessFull Added"
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetAllStudents()
        {
            var data = await _Service.GetAll();
            return Ok(data);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudentById(int id)
        {
            var data = await _Service.GetById(id);

            if (data == null)
                return NotFound("Student Not Found");

            return Ok(data);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateStudent([FromBody] Student s)
        {
            if (s == null)
                return BadRequest("Invalid Request");

            var result = await _Service.Update(s);

            if (result == null)
                return NotFound("Student Not Found");

            return Ok(new
            {
                Data = result,
                Message = "Student Updated Successfully"
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var result = await _Service.Delete(id);

            if (!result)
                return NotFound("Student not Found");
            return Ok("Student Deleted Succesfully");
        }
    }
}
