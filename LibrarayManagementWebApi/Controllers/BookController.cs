using LibrarayManagementWebApi.DTOs.BookDTOs;
using LibrarayManagementWebApi.Interfaces.IServices;
using Microsoft.AspNetCore.Mvc;

namespace LibrarayManagementWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BookController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_bookService.GetAll());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var book = _bookService.GetById(id);

            if (book == null)
                return NotFound();

            return Ok(book);
        }

        [HttpPost]
        public IActionResult Add(CreateBookDTOs dto)
        {
            _bookService.Add(dto);

            return Ok("Book Added Successfully.");
        }

        [HttpPut]
        public IActionResult Update(UpdateBookDTOs dto)
        {
            _bookService.Update(dto);

            return Ok("Book Updated Successfully.");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _bookService.Delete(id);

            return Ok("Book Deleted Successfully.");
        }
    }
}
