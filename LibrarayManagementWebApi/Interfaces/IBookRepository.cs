using LibrarayManagementWebApi.Interfaces.Generaic;
using LibrarayManagementWebApi.Models;  
namespace LibrarayManagementWebApi.Interfaces
{
    public interface IBookRepository:IGeneraicWriteRepository<Book>,
        IGeneraicReadRepository<Book>
    {
    }
}
