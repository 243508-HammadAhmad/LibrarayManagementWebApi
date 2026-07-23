using Shared.DTO.AuthorDTOs;
using Shared.Results;

namespace BAL.IServices
{
    public interface IAuthorService
    {
        Task<IEnumerable<AuthorDto>> GetAllAsync();
        Task<Result<AuthorDto?>> GetByIdAsync(int id);
        Task<Result> Add(CreateAuthorDTO dto);
        Task Update(UpdateAuthorDTO dto);
        Task <Result>Delete(int id);

    }
}
