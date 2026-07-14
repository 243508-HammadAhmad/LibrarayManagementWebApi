using Microsoft.EntityFrameworkCore;
using DAL.Interfaces;

namespace DAL.Interfaces.Generaic
{
    public interface IGeneraicReadRepository<T> where T : class
    {
        IEnumerable<T> GetAll();
        T? GetById(int id);



    }
}
