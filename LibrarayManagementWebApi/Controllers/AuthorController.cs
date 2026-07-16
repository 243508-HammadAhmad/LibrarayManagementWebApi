
using BAL.Exceptions;
using BAL.IServices;
using Microsoft.AspNetCore.Mvc;
using Shared.DTO.AuthorDTOs;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorController : ControllerBase
    {
        private readonly IAuthorService _authorService;

        public AuthorController(IAuthorService authorService)
        {
            _authorService = authorService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllasync()
        {
            return Ok(await _authorService.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var author =await _authorService.GetByIdAsync(id);
         

            if (author == null)
                throw new NotFoundException("Author not found.");

            return Ok(author);
        }

        [HttpPost]
        public async Task< IActionResult> Add(CreateAuthorDTO dto)
        {
            await _authorService.Add(dto);

            return Ok("Author Added Successfully.");
        }

        [HttpPut]
        public async Task< IActionResult> Update(UpdateAuthorDTO dto)
        {
            await _authorService.Update(dto);

            return Ok("Author Updated Successfully.");
        }

        [HttpDelete("{id}")]
        public async Task< IActionResult> Delete(int id)
        {
            await _authorService.Delete(id);

            return Ok("Author Deleted Successfully.");
        }
    }
}