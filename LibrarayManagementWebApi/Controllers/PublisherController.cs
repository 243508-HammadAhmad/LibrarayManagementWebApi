
using BAL.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.DTO.PublisherDTOs;
using Shared.Helpers;

namespace API.Controllers
{
    [Authorize(Roles = nameof(Roles.Admin))]
    [Route("api/[controller]")]
    [ApiController]
    public class PublisherController : ControllerBase
    {
        private readonly IPublisherService _publisherservice;

        public PublisherController(IPublisherService publisherservice)
        {
            _publisherservice = publisherservice;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            return Ok(await _publisherservice.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var publish =await _publisherservice.GetByIdAsync(id);

            if (publish == null)
                return NotFound();

            return Ok(publish);
        }

        [HttpPost]
        public async Task<IActionResult> Add(CreatePublisherDTOs dto)
        {
            await _publisherservice.Add(dto);

            return Ok("Publisher Added Successfully.");
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdatePublisherDTOs dto)
        {
           await _publisherservice.Update(dto);

            return Ok("Publisher Updated Successfully.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
           await _publisherservice.Delete(id);

            return Ok("Publisher Deleted Successfully.");
        }
    }
}