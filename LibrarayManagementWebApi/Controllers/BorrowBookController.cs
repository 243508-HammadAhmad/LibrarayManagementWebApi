using LibrarayManagementWebApi.DTOs.BorrowBooksDTOs;
using LibrarayManagementWebApi.Interfaces.IServices;
using LibrarayManagementWebApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibrarayManagementWebApi.Controllers
{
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
        public IActionResult GetAll()
        {
            return Ok(_borrowRecordService.GetAll());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var record = _borrowRecordService.GetById(id);

            if (record == null)
                return NotFound();

            return Ok(record);
        }

        [HttpPost]
        public IActionResult Add(CreateBorrowBookDTOs dto)
        {
            _borrowRecordService.Add(dto);

            return Ok("Borrow Record Added Successfully.");
        }

        [HttpPut]
        public IActionResult Update(UpdateBorrowBookDTOs dto)
        {
            _borrowRecordService.Update(dto);

            return Ok("Borrow Record Updated Successfully.");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _borrowRecordService.Delete(id);

            return Ok("Borrow Record Deleted Successfully.");
        }
    }
}
