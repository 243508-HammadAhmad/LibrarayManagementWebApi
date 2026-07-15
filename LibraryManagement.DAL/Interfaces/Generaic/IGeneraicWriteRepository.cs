using DAL.Interfaces.Generaic;
namespace DAL.Interfaces.Generaic
{
    public interface IGeneraicWriteRepository<T> :
        IGeneraicReadRepository<T>
        where T : class
    {
        Task Add(T entity);
        void Update(T entity);
        void Delete(T entity);
    }
}
