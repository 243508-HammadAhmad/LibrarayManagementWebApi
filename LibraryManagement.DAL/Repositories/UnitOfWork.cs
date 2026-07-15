using DAL.Data;
using DAL.Interfaces;
using DAL.Interfaces.Generaic;

using DAL.Models;

namespace DAL.Repositories
{
    public class UnitOfWork:IUnitOfWork
    {

        private readonly APPDbContext _context;
        private readonly IRepositoryFactory _repositoryFactory;

        public UnitOfWork(
            APPDbContext context,
            IRepositoryFactory repositoryFactory)
        {
            _context = context;
            _repositoryFactory = repositoryFactory;
        }

        public TRepository Repository<TRepository>()
            where TRepository : class
        {
            return _repositoryFactory.GetRepository<TRepository>();
        }
        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
