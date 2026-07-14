using DAL.Interfaces.Generaic;
using DAL.Models;
namespace DAL.Interfaces
{
    public interface IBookRepository:IGeneraicWriteRepository<Book>,
        IGeneraicReadRepository<Book>
    {
    }
}
