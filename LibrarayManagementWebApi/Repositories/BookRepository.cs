using LibrarayManagementWebApi.Data;
using LibrarayManagementWebApi.Interfaces;
using LibrarayManagementWebApi.Models;

namespace LibrarayManagementWebApi.Repositories
{
    public class BookRepository : GeneraicRepository<Book>, IBookRepository
    {
        public BookRepository(LiraryManagementWebApiContext context)
            : base(context)
        {
        }
    }
}