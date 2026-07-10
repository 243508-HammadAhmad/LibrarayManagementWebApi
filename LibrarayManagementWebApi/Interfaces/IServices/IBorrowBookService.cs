using LibrarayManagementWebApi.DTOs.AuthorDTOs;
using LibrarayManagementWebApi.DTOs.BorrowBooksDTOs;

namespace LibrarayManagementWebApi.Interfaces.IServices
{
    public interface IBorrowBookService
    {
        IEnumerable<BorrowRecordDto> GetAll();
        BorrowRecordDto? GetById(int id);
        void Add(CreateBorrowBookDTOs dto);
        void Update(UpdateBorrowBookDTOs dto);
        void Delete(int id);

    }
}
