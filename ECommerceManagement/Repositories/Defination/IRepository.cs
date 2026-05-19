//namespace ECommerceManagement.Repositories.Defination
//{
//    public interface IRepository
//    {
//    }
//}

using ECommerceManagement.Entity;
using System.Linq.Expressions;

namespace ProductManagment.Repositories.Defination
{
    public interface IRepository<T> where T : BaseEntity
    {
        
        Task<T?> GetByIdAsync(long id, params Expression<Func<T, object>>[] includes);

        
        Task<IEnumerable<T>> GetAllAsync(int page = 1, int pageSize = 10,
            params Expression<Func<T, object>>[] includes);

        
        Task<T> AddAsync(T entity);

        
        Task<T> UpdateAsync(T entity);

        Task<int> CountAsync();
        Task<bool> DeleteAsync(T entity);
    }
}
