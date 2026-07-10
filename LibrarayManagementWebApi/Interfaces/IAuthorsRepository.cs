using LibrarayManagementWebApi.Interfaces.Generaic;
using LibrarayManagementWebApi.Models;

namespace LibrarayManagementWebApi.Interfaces
{
    public interface IAuthorRepository :
        IGeneraicReadRepository<Author>,
        IGeneraicWriteRepository<Author>
    {
    }
}