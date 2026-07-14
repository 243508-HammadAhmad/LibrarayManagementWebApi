using DAL.Data;
using DAL.Interfaces;
using DAL.Interfaces.Generaic;

using DAL.Models;

namespace DAL.Repositories
{
    public class BookRepository : GeneraicRepository<Book>, IBookRepository
    {
        public BookRepository(APPDbContext context)
            : base(context)
        {
        }
    }
}