using CategoryProductCrud7.Entity.Model;

namespace CategoryProductCrud7.Repository.Definition
{
    public interface IRepository<T> where T : class
    {
        Task<List<T>> GetAllAsync
           (int page = 1, int pageSize = 10);

        Task<T> GetById(int id);

        Task<T> Add(T entity);

        Task<T> Update(T entity);

        Task<bool> Delete(T entity);

        Task<bool> SaveAndChangesAsync();

    }
}
