using DAL.Interfaces.Generaic;
using DAL.Models;
namespace DAL.Interfaces
{
    public interface IPublisherRepository: IGeneraicReadRepository<Publisher>, IGeneraicWriteRepository<Publisher>
    {
    }
}
