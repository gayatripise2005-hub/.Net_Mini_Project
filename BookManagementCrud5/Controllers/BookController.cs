using BookManagementCrud5.Entity;
using BookManagementCrud5.Service.Defintion;
using Microsoft.AspNetCore.Mvc;

namespace BookManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _service;

        public BooksController(IBookService service)
        {
            _service = service;
        }


        [HttpPost]
        public async Task<IActionResult>CreateBook([FromBody] Book book)
        {
            var result = await _service.Add(book);

            return Ok(new
            {
                data = result,
                message ="Book created successfully"
            });
        }


        [HttpGet]
        public async Task<IActionResult> GetAll
            ( int page = 1,int pageSize = 10)
        {
            var data = await _service.GetAll(page, pageSize);

            return Ok(data);
        }


        [HttpGet("sort-by-price")]
        public async Task<IActionResult> SortByPrice()
        {
            var data = await _service.GetBooksSortedByPrice();

            return Ok(data);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _service.GetById(id);

            if (data == null)
            {
                return NotFound("Book not found");
            }

            return Ok(data);
        }


        [HttpPut]
        public async Task<IActionResult>Update([FromBody] Book book)
        {
            var result = await _service.Update(book);

            return Ok(new
            {
                data = result,
                message ="Book updated successfully"
            });
        }


        [HttpDelete]
        public async Task<IActionResult> Delete([FromBody] Book book)
        {
            var result =await _service.Delete(book);

            return result ? Ok("Deleted") : NotFound();
        }
    }
}