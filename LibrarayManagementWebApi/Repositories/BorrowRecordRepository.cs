using LibrarayManagementWebApi.Data;
using LibrarayManagementWebApi.Interfaces;
using LibrarayManagementWebApi.Models;

namespace LibrarayManagementWebApi.Repositories
{
    public class BorrowRecordRepository : GeneraicRepository<BorrowRecord>, IBorrowRecordRepository
    {
        public BorrowRecordRepository(LiraryManagementWebApiContext context)
            : base(context)
        {
        }
    }
}