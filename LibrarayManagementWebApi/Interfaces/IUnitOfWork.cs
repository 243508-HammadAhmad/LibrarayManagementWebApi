using LibrarayManagementWebApi.Interfaces;

public interface IUnitOfWork
{
    TRepository Repository<TRepository>() where TRepository : class;

    void SaveChanges();
}