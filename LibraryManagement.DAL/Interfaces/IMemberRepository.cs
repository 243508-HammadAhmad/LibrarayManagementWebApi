using DAL.Interfaces.Generaic;
using DAL.Models;
namespace DAL.Interfaces
{
    public interface IMemberRepository:IGeneraicWriteRepository<Member>,
        IGeneraicReadRepository<Member>
    {
    }
}
