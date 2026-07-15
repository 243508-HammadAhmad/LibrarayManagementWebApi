using Shared.DTO.BorrowBooksDTOs;

namespace BAL.IServices
{
    public interface IBorrowBookService
    {
        Task<IEnumerable<BorrowBook>> GetAllAsync();
        Task<BorrowBook?> GetByIdAsync(int id);
        Task Add(CreateBorrowBookDTOs dto);
        Task Update(UpdateBorrowBookDTOs dto);
        Task Delete(int id);

    }
}
