using LibrarayManagementWebApi.Models;
using LibrarayManagementWebApi.Interfaces.Generaic;

namespace LibrarayManagementWebApi.Interfaces
{
    public interface IPublisherRepository: IGeneraicReadRepository<Publisher>, IGeneraicWriteRepository<Publisher>
    {
    }
}
