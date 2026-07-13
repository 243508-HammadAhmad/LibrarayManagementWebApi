using LibrarayManagementWebApi.DTOs.BorrowBooksDTOs;

namespace LibraryManagement.API.IServices
{
    public interface IBorrowBookService
    {
        IEnumerable<BorrowBook> GetAll();
        BorrowBook? GetById(int id);
        void Add(CreateBorrowBookDTOs dto);
        void Update(UpdateBorrowBookDTOs dto);
        void Delete(int id);

    }
}
