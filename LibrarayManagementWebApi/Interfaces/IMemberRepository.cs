using LibrarayManagementWebApi.Interfaces.Generaic;
using LibrarayManagementWebApi.Models;

namespace LibrarayManagementWebApi.Interfaces
{
    public interface IMemberRepository:IGeneraicWriteRepository<Member>,
        IGeneraicReadRepository<Member>
    {
    }
}
