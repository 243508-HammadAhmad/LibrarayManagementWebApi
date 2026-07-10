using Microsoft.EntityFrameworkCore;
using LibrarayManagementWebApi.Interfaces.Generaic;
using LibrarayManagementWebApi.Models;

using System.Runtime.CompilerServices;
namespace LibrarayManagementWebApi.Repositories
{
    public class GeneraicRepository<T>: IGeneraicReadRepository<T>,IGeneraicWriteRepository<T> where T : class
    {
        protected readonly LiraryManagementWebApiContext _context;
        protected readonly DbSet<T> _dbSet;

        public GeneraicRepository(LiraryManagementWebApiContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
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
