using Shared.DTO.CategoryDTOs;




namespace BAL.IServices
{
    public interface IcategoryService
    {
        Task<IEnumerable<CategoryDto>> GetAllAsync();
        Task <CategoryDto?> GetByIdAsync(int id);
        Task Add(CreateCategoryDTOs dto);
        Task Update(UpdateCategoryDTOs dto);
        Task Delete(int id);

    }
}
