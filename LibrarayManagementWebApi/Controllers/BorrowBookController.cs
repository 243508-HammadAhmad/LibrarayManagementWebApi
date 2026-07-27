
using BAL.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.DTO.BorrowBooksDTOs;
using Shared.Helpers;

namespace API.Controllers
{
    [Authorize(Roles = $"{nameof(Roles.Admin)},{nameof(Roles.User)}")]
    [Route("api/[controller]")]
    [ApiController]
    public class BorrowRecordController : ControllerBase
    {
        private readonly IBorrowBookService _borrowRecordService;

        public BorrowRecordController(IBorrowBookService borrowRecordService)
        {
            _borrowRecordService = borrowRecordService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            return Ok(await _borrowRecordService.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult>GetByIdAsync(int id)
        {
            var record =await _borrowRecordService.GetByIdAsync(id);

            if (record == null)
                return NotFound();

            return Ok(record);
        }

        [HttpPost]
        public async Task<IActionResult> Add(CreateBorrowBookDTOs dto)
        {
           await _borrowRecordService.Add(dto);

            return Ok("Borrow Record Added Successfully.");
        }

        [HttpPut]
        public IActionResult Update(UpdateBorrowBookDTOs dto)
        {
            _borrowRecordService.Update(dto);

            return Ok("Borrow Record Updated Successfully.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
           await _borrowRecordService.Delete(id);

            return Ok("Borrow Record Deleted Successfully.");
        }
    }
}
