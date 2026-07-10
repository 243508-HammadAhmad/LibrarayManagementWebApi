using LibrarayManagementWebApi.DTOs.AuthorDTOs;
using LibrarayManagementWebApi.DTOs.CategoryDTOs;
using LibrarayManagementWebApi.DTOs.MemberDTOs;

namespace LibrarayManagementWebApi.Interfaces.IServices
{
    public interface IcategoryService
    {
        IEnumerable<CategoryDto> GetAll();
        CategoryDto? GetById(int id);
        void Add(CreateMemberDTOs dto);
        void Update(UpdateMemberDTOs dto);
        void Delete(int id);

    }
}
