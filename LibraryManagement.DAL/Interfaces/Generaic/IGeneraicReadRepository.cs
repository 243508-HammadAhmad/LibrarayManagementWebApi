using Microsoft.EntityFrameworkCore;
using DAL.Interfaces;

namespace DAL.Interfaces.Generaic
{
    public interface IGeneraicReadRepository<T> where T : class
    {
        Task <IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);



    }
}
