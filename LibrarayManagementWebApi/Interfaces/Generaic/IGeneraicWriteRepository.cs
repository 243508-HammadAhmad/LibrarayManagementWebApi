namespace LibrarayManagementWebApi.Interfaces.Generaic
{
    public interface IGeneraicWriteRepository<T> where T : class
    {
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);



    }
}
