using Shared.DTO.BookDTOs;

namespace BAL.IServices
{
    public interface IBookService
    {
        IEnumerable<BookDto> GetAll();
        BookDto? GetById(int id);
        void Add(CreateBookDTOs dto);
        void Update(UpdateBookDTOs dto);
        void Delete(int id);

    }
}
