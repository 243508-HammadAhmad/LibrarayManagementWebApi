using Shared.DTO.AuthorDTOs;

namespace BAL.IServices
{
    public interface IAuthorService
    {
        Task<IEnumerable<AuthorDto>> GetAllAsync();
        Task<AuthorDto?> GetByIdAsync(int id);
        Task Add(CreateAuthorDTO dto);
        Task Update(UpdateAuthorDTO dto);
        Task Delete(int id);

    }
}
