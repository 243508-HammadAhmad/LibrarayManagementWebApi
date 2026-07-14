using DAL.Interfaces.Generaic;
using DAL.Models;

namespace DAL.Interfaces
{
    public interface IAuthorRepository :
        IGeneraicReadRepository<Author>,
        IGeneraicWriteRepository<Author>
    {
    }
}