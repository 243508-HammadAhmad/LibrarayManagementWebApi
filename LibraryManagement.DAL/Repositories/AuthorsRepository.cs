using DAL.Data;
using DAL.Interfaces;
using DAL.Interfaces.Generaic;
using DAL.Models;

namespace DAL.Repositories
{
    public class AuthorRepository : GeneraicRepository<Author>, IAuthorRepository
    {
        public AuthorRepository(APPDbContext context)
            : base(context)
        {
        }
    }
}