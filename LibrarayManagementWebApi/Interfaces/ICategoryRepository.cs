using LibrarayManagementWebApi.Models;
using LibrarayManagementWebApi.Interfaces.Generaic;

namespace LibrarayManagementWebApi.Interfaces
{
    public interface ICategoryRepository: IGeneraicWriteRepository<Category>,
        IGeneraicReadRepository<Category>
    {
    }
}
