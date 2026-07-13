using LibrarayManagementWebApi.DTOs.CategoryDTOs;
using LibrarayManagementWebApi.Interfaces.IServices;
using Microsoft.AspNetCore.Mvc;

namespace LibrarayManagementWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly IcategoryService _categoryService;

        public CategoryController(IcategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_categoryService.GetAll());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var category = _categoryService.GetById(id);

            if (category == null)
                return NotFound();

            return Ok(category);
        }

        [HttpPost]
        public IActionResult Add(CreateCategoryDTOs dto)
        {
            _categoryService.Add(dto);

            return Ok("Category Added Successfully.");
        }

        [HttpPut]
        public IActionResult Update(UpdateCategoryDTOs dto)
        {
            _categoryService.Update(dto);

            return Ok("Category Updated Successfully.");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _categoryService.Delete(id);

            return Ok("Category Deleted Successfully.");
        }
    }
}
