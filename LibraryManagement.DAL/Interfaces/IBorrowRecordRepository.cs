using DAL.Interfaces.Generaic;
using DAL.Models;
namespace DAL.Interfaces
{
    public interface IBorrowRecordRepository:IGeneraicWriteRepository<BorrowRecord>,
        IGeneraicReadRepository<BorrowRecord>
    {
    }
}
