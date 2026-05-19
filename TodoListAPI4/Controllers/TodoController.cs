using Microsoft.AspNetCore.Mvc;
using TodoListAPI4.Entity;
using TodoListAPI4.Service.Definition;

namespace TodoListAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoController : ControllerBase
    {
        private readonly ITodoItemService _service;

        public TodoController(ITodoItemService service)
        {
            _service = service;
        }

     
        [HttpPost]
        public async Task<IActionResult> CreateTodo(
            [FromBody] TodoItem todo)
        {
            if (todo == null)
            {
                return BadRequest("Invalid Request");
            }

            var result = await _service.Add(todo);

            return Ok(new
            {
                data = result,
                message = "Todo created successfully"
            });
        }


        [HttpGet]
        public async Task<IActionResult> GetAll
            (int page = 1, int pageSize = 10)
        {
            var data = await _service.GetAll(page, pageSize);

            return Ok(data);
        }

        [HttpGet("{id}")]

        public async Task<IActionResult>
            GetById(int id)
        {
            var data = await _service.GetById(id);

            if (data == null)
            {
                return NotFound("Todo not found");
            }

            return Ok(data);
        }

       
        [HttpPut]

        public async Task<IActionResult>
            Update([FromBody] TodoItem todo)
        {
            if (todo == null)
            {
                return BadRequest ("Invalid Request");
            }

            var result = await _service.Update(todo);

            return Ok(new
            {
                data = result,
                message = "Todo updated successfully"
            });
        }

        [HttpDelete]

        public async Task<IActionResult>
         Delete([FromBody] TodoItem todo)
        {
            if (todo == null)
            {
                return BadRequest ("Invalid Request");
            }

            var result = await _service.Delete(todo);

            if (!result)
            {
                return NotFound ("Todo not found");
            }

            return Ok("Todo deleted successfully");
        }


        [HttpPut("complete/{id}")]

        public async Task<IActionResult>
            MarkComplete(int id)
        {
            var todo = await _service .GetById(id);

            if (todo == null)
            {
                return NotFound ("Todo not found");
            }

            todo.IsCompleted = true;

            await _service.Update(todo);

            return Ok ("Todo marked as completed");
        }
    }
}