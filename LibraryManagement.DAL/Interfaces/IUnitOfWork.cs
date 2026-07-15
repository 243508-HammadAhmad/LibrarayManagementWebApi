using DAL.Interfaces;

public interface IUnitOfWork
{
    TRepository Repository<TRepository>() where TRepository : class;

    Task<int> SaveChangesAsync();
}