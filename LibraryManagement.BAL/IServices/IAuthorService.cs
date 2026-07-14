using Shared.DTO.AuthorDTOs;

namespace BAL.IServices
{
    public interface IAuthorService
    {
        IEnumerable<AuthorDto> GetAll();
        AuthorDto? GetById(int id);
        void Add(CreateAuthorDTO dto);
        void Update(UpdateAuthorDTO dto);
        void Delete(int id);

    }
}
