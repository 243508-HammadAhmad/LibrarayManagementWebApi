using LibrarayManagementWebApi.DTOs.AuthorDTOs;

namespace LibrarayManagementWebApi.Interfaces.IServices
{
    public interface IBookService
    {
        IEnumerable<AuthorDto> GetAll();
        AuthorDto? GetById(int id);
        void Add(CreateAuthorDTOs dto);
        void Update(UpdateAuthorDTOs dto);
        void Delete(int id);

    }
}
