
using BAL.Exceptions;
using BAL.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.DTO.AuthorDTOs;
using Shared.Helpers;
using Shared.Results;

namespace API.Controllers
{
    [Authorize(Roles = nameof(Roles.Admin))]
    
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
            var result =await _authorService.GetByIdAsync(id);


            if (result.IsFailure)
                return NotFound(result.Error);

            return Ok(result.Value);
        }

        [HttpPost]
        public async Task< IActionResult> Add(CreateAuthorDTO dto)
        {
           Result result= await _authorService.Add(dto);
            if (result.IsFailure)
            {
                return BadRequest(result.Error);
            }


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
            var result=await _authorService.Delete(id);
            if (result.IsFailure)
            {
                return BadRequest(result.Error);
            }
            return Ok("Author deleted");
           
        }
    }
}