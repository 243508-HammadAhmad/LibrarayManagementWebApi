
using LibrarayManagementWebApi.DTOs.AuthorDTOs;
using LibrarayManagementWebApi.Interfaces.IServices;
using Microsoft.AspNetCore.Mvc;

namespace LibrarayManagementWebApi.Controllers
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
        public IActionResult GetAll()
        {
            return Ok(_authorService.GetAll());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var author = _authorService.GetById(id);

            if (author == null)
                return NotFound();

            return Ok(author);
        }

        [HttpPost]
        public IActionResult Add(CreateAuthorDTOs dto)
        {
            _authorService.Add(dto);

            return Ok("Author Added Successfully.");
        }

        [HttpPut]
        public IActionResult Update(UpdateAuthorDTOs dto)
        {
            _authorService.Update(dto);

            return Ok("Author Updated Successfully.");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _authorService.Delete(id);

            return Ok("Author Deleted Successfully.");
        }
    }
}