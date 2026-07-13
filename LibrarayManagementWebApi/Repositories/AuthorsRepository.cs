using LibrarayManagementWebApi.Data;
using LibrarayManagementWebApi.Interfaces;
using LibrarayManagementWebApi.Models;

namespace LibrarayManagementWebApi.Repositories
{
    public class AuthorRepository : GeneraicRepository<Author>, IAuthorRepository
    {
        public AuthorRepository(LiraryManagementWebApiContext context)
            : base(context)
        {
        }
    }
}