using Shared.DTO.CategoryDTOs;




namespace BAL.IServices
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
