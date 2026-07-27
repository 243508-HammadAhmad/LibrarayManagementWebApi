
using BAL.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.DTO.MemberDTOs;
using Shared.Helpers;

namespace API.Controllers
{
    [Authorize(Roles = $"{nameof(Roles.Admin)},{nameof(Roles.User)}")]
    [Route("api/[controller]")]
    [ApiController]
    public class MemberController : ControllerBase
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            return Ok(await _memberService.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var member =await _memberService.GetByIdAsync(id);

            if (member == null)
                return NotFound();

            return Ok(member);
        }

        [HttpPost]
        public async Task<IActionResult> Add(CreateMemberDTOs dto)
        {
           await _memberService.Add(dto);

            return Ok("Member Added Successfully.");
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateMemberDTOs dto)
        {
           await _memberService.Update(dto);

            return Ok("Member Updated Successfully.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _memberService.Delete(id);

            return Ok("Member Deleted Successfully.");
        }
    }
}
