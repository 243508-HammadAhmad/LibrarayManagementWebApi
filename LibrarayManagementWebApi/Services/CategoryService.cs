using LibrarayManagementWebApi.Interfaces.IServices;
using LibrarayManagementWebApi.DTOs.CategoryDTOs;
using LibrarayManagementWebApi.Interfaces;
using LibrarayManagementWebApi.Models;

namespace LibrarayManagementWebApi.Services
{
    public class CategoriesService : IcategoryService
    {
        protected readonly IUnitOfWork _unitOfWork;

        public CategoriesService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<CategoryDto> GetAll()
        {
            var categories = _unitOfWork.Category.GetAll();

            return categories.Select(c => new CategoryDto
            {
                CategoryId = c.CategoryId,
                CategoryName = c.CategoryName
            });
        }

        public CategoryDto? GetById(int id)
        {
            var category = _unitOfWork.Category.GetById(id);

            if (category == null)
                return null;

            return new CategoryDto
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName
            };
        }

        public void Add(CreateCategoryDTOs dto)
        {
            var category = new Category
            {
                CategoryName = dto.CategoryName
            };

            _unitOfWork.Category.Add(category);
            _unitOfWork.SaveChanges();
        }

        public void Update(UpdateCategoryDTOs dto)
        {
            var category = _unitOfWork.Category.GetById(dto.CategoryId);
            if (category == null)
                return;

            category.CategoryName = dto.CategoryName;

            _unitOfWork.Category.Update(category);
            _unitOfWork.SaveChanges();
        }

        public void Delete(int id)
        {
            var category = _unitOfWork.Category.GetById(id);

            if (category == null)
                return;

            _unitOfWork.Category.Delete(category);
            _unitOfWork.SaveChanges();
        }
    }
}
