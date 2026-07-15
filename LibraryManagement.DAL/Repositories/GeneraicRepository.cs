using Microsoft.EntityFrameworkCore;
using DAL.Interfaces.Generaic;
using DAL.Data;
using DAL.Interfaces;


namespace DAL.Repositories
{
    public class GeneraicRepository<T> : IGeneraicWriteRepository<T> where T : class
    {
        protected readonly IAppDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public GeneraicRepository(IAppDbContext context)
        {
            _context = context;
            _dbSet = _context.GetDbSet<T>();
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task  <T?> GetByIdAsync(int id)
        {
            return await  _dbSet.FindAsync(id);
        }

        public async Task Add(T entity)
        {
            await _dbSet.AddAsync(entity);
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
