
using LibrarayManagementWebApi.DTOs.CategoryDTOs;
using LibrarayManagementWebApi.DTOs.MemberDTOs;

namespace LibrarayManagementWebApi.Interfaces.IServices
{
    public interface IcategoryService
    {
        IEnumerable<CategoryDto> GetAll();
        CategoryDto? GetById(int id);
        void Add(CreateCategoryDTOs dto);
        void Update(UpdateCategoryDTOs dto);
        void Delete(int id);

    }
}
