using BAL.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.DTO.CategoryDTOs;
using Shared.Helpers;

namespace API.Controllers
{
    [Authorize(Roles = $"{nameof(Roles.Admin)},{nameof(Roles.User)}")]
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
        public async Task<IActionResult> GetAllAsync()
        {
            return Ok(await _categoryService.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var category =await _categoryService.GetByIdAsync(id);

            if (category == null)
                return NotFound();

            return Ok(category);
        }

        [HttpPost]
        public async Task<IActionResult> Add(CreateCategoryDTOs dto)
        {
           await _categoryService.Add(dto);

            return Ok("Category Added Successfully.");
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateCategoryDTOs dto)
        {
           await _categoryService.Update(dto);

            return Ok("Category Updated Successfully.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
           await _categoryService.Delete(id);

            return Ok("Category Deleted Successfully.");
        }
    }
}
