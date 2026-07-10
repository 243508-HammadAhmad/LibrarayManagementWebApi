using LibrarayManagementWebApi.Interfaces.Generaic;
using LibrarayManagementWebApi.Models;

namespace LibrarayManagementWebApi.Interfaces
{
    public interface IBorrowRecordRepository:IGeneraicWriteRepository<BorrowRecord>,
        IGeneraicReadRepository<BorrowRecord>
    {
    }
}
