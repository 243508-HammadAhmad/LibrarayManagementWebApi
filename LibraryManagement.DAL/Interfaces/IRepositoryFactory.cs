namespace DAL.Interfaces
{
    public interface IRepositoryFactory
    {
        TRepository GetRepository<TRepository>()
            where TRepository : class;
    }
}
