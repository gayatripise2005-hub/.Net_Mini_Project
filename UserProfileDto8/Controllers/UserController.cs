using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.Metrics;
using UserProfileDto8.DTO;
using UserProfileDto8.Entity;
using UserProfileDto8.Service.Definition;

namespace UserProfileDto8.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _Service;

        public UserController(IUserService Service)
        {
            _Service = Service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync(int page = 1, int pageSize = 10)
        {
            var users = await _Service.GetAllAsync(page, pageSize);
            return Ok(users);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _Service.GetById(id);

            if (user == null)
                return NotFound("User not found");

            return Ok(user);
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser(
            [FromBody] UserCreateDto dto)
        {
            if (dto == null)
            {
                return BadRequest("invalid Request");
            }

            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                Password = dto.Password,
                Phone = dto.Phone
            };

            var obj = await _Service.Add(user);

            return Ok(new
            {
                data = obj,
                Message = "User created successfully"
            });
        }

        [HttpPut]
        public async Task<IActionResult> Update(
            [FromBody] User user)
        {
            if (user == null)
            {
                return BadRequest("invalid Request");
            }

            var obj = await _Service.Update(user);

            if (obj == null)
            {
                return NotFound("User not found");
            }

            return Ok(new
            {
                data = obj,
                Message = "User updated successfully"
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(User id)
        {
            var result = await _Service.Delete(id);

            if (!result)
            {
                return NotFound("User not found");
            }

            return Ok("User deleted successfully");

        }
    }
}