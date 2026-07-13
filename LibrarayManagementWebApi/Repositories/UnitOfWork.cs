using LibrarayManagementWebApi.Data;
using LibrarayManagementWebApi.Interfaces;
using LibrarayManagementWebApi.Interfaces.Generaic;
namespace LibrarayManagementWebApi.Repositories
{
    public class UnitOfWork:IUnitOfWork
    {

        private readonly LiraryManagementWebApiContext _context;
        private readonly IRepositoryFactory _repositoryFactory;

        public UnitOfWork(
            LiraryManagementWebApiContext context,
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
        public void SaveChanges()
        {
            _context.SaveChanges();
        }
    }
}
