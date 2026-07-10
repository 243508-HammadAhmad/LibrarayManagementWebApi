using Microsoft.EntityFrameworkCore;
using LibrarayManagementWebApi.Interfaces;

namespace LibrarayManagementWebApi.Interfaces.Generaic
{
    public interface IGeneraicReadRepository<T> where T : class
    {
        IEnumerable<T> GetAll();
        T? GetById(int id);



    }
}
