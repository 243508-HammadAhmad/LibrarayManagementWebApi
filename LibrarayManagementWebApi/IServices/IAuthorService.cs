using LibrarayManagementWebApi.DTOs.AuthorDTOs;

namespace LibraryManagement.API.IServices
{
    public interface IAuthorService
    {
        IEnumerable<AuthorDto> GetAll();
        AuthorDto? GetById(int id);
        void Add(CreateAuthorDTOs dto);
        void Update(UpdateAuthorDTOs dto);
        void Delete(int id);

    }
}
