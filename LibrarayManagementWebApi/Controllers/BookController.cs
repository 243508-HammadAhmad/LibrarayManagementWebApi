
using BAL.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.DTO.BookDTOs;
using Shared.Helpers;

namespace API.Controllers
{
    [Authorize(Roles = nameof(Roles.Admin))]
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
        public async Task<IActionResult> GetAllAsync()
        {
            return Ok(await _bookService.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var book =await _bookService.GetByIdAsync(id);

            if (book == null)
                return NotFound();

            return Ok(book);
        }

        [HttpPost]
        public async Task<IActionResult> Add(CreateBookDTOs dto)
       
        {
            await _bookService.Add(dto);

            return Ok("Book Added Successfully.");
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateBookDTOs dto)
        {
           await _bookService.Update(dto);

            return Ok("Book Updated Successfully.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _bookService.Delete(id);

            return Ok("Book Deleted Successfully.");
        }
    }
}
