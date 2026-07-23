using BAL.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shared.DTO.AuthDTOs;
using Shared.Results;


namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService service)
        {
            _authService = service;
        }


        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterUserDTO dto)
        {
            Result result = await _authService.Register(dto);
            if (result.IsFailure)
            {
                return BadRequest(result.Error);
            }
            return Ok("Added");


        }
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDTO dto)
        {
            Result<string> result = await _authService.Login(dto);

            if (result.IsFailure)
            {
                return BadRequest(result.Error);
            }

            return Ok(result.Value);
        }
    }
}
