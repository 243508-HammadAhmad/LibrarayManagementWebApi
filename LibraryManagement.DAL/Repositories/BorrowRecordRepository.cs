using DAL.Data;
using DAL.Interfaces;
using DAL.Interfaces.Generaic;

using DAL.Models;

namespace DAL.Repositories
{
    public class BorrowRecordRepository : GeneraicRepository<BorrowRecord>, IBorrowRecordRepository
    {
        public BorrowRecordRepository(APPDbContext context)
            : base(context)
        {
        }
    }
}