using LibrarayManagementWebApi.DTOs.MemberDTOs;
using LibrarayManagementWebApi.Interfaces.IServices;
using Microsoft.AspNetCore.Mvc;

namespace LibrarayManagementWebApi.Controllers
{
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
        public IActionResult GetAll()
        {
            return Ok(_memberService.GetAll());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var member = _memberService.GetById(id);

            if (member == null)
                return NotFound();

            return Ok(member);
        }

        [HttpPost]
        public IActionResult Add(CreateMemberDTOs dto)
        {
            _memberService.Add(dto);

            return Ok("Member Added Successfully.");
        }

        [HttpPut]
        public IActionResult Update(UpdateMemberDTOs dto)
        {
            _memberService.Update(dto);

            return Ok("Member Updated Successfully.");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _memberService.Delete(id);

            return Ok("Member Deleted Successfully.");
        }
    }
}
