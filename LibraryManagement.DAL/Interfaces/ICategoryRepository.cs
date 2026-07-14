using DAL.Interfaces.Generaic;
using DAL.Models;
namespace DAL.Interfaces
{
    public interface ICategoryRepository: IGeneraicWriteRepository<Category>,
        IGeneraicReadRepository<Category>
    {
    }
}
