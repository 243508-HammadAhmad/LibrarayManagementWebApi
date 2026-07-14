using Microsoft.EntityFrameworkCore;
using DAL.Interfaces.Generaic;
using DAL.Data;


namespace DAL.Repositories
{
    public class GeneraicRepository<T> : IGeneraicWriteRepository<T> where T : class
    {
        protected readonly Data.APPDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public GeneraicRepository(Data.APPDbContext context)
        {
            _context = context;
            _dbSet = _context.GetDbSet<T>();
        }

        public IEnumerable<T> GetAll()
        {
            return _dbSet.ToList();
        }

        public T? GetById(int id)
        {
            return _dbSet.Find(id);
        }

        public void Add(T entity)
        {
            _dbSet.Add(entity);
        }

        public void Update(T entity)
        {
            _dbSet.Update(entity);
        }

        public void Delete(T entity)
        {
            _dbSet.Remove(entity);
        }
    }
}
