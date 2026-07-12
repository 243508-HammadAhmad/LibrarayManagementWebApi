
using LibrarayManagementWebApi.DTOs.PublisherDTOs;
using LibrarayManagementWebApi.Interfaces.IServices;
using Microsoft.AspNetCore.Mvc;

namespace LibrarayManagementWebApi.Controllers
{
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
        public IActionResult GetAll()
        {
            return Ok(_publisherservice.GetAll());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var publish = _publisherservice.GetById(id);

            if (publish == null)
                return NotFound();

            return Ok(publish);
        }

        [HttpPost]
        public IActionResult Add(CreatePublisherDTOs dto)
        {
            _publisherservice.Add(dto);

            return Ok("Publisher Added Successfully.");
        }

        [HttpPut]
        public IActionResult Update(UpdatePublisherDTOs dto)
        {
            _publisherservice.Update(dto);

            return Ok("Publisher Updated Successfully.");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _publisherservice.Delete(id);

            return Ok("Publisher Deleted Successfully.");
        }
    }
}