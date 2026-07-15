using Shared.DTO.BookDTOs;

namespace BAL.IServices
{
    public interface IBookService
    {
        Task<IEnumerable<BookDto>> GetAllAsync();
        Task<BookDto?> GetByIdAsync(int id);
        Task Add(CreateBookDTOs dto);
        Task Update(UpdateBookDTOs dto);
        Task Delete(int id);

    }
}
