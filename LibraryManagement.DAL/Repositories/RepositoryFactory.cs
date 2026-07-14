using DAL.Interfaces;
using Microsoft.Extensions.DependencyInjection;
namespace DAL.Repositories
{
    public class RepositoryFactory:IRepositoryFactory
    {
        private readonly IServiceProvider _serviceProvider;

        public RepositoryFactory(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public TRepository GetRepository<TRepository>()
            where TRepository : class
        {
            return _serviceProvider.GetRequiredService<TRepository>();
        }
    }
}
