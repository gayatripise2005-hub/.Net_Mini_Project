using Microsoft.EntityFrameworkCore;
using ECommerceManagement.Data;
using ECommerceManagement.Entity;
using ECommerceManagement.Repositories;

using ProductManagment.Repositories.Defination;
using System.Linq.Expressions;

namespace ECommerceManagement.Repositories.Implementation
{
    public class Repository<T>:IRepository<T> where T : BaseEntity      
    {
        private readonly ApplicationDbContext _context;
        private readonly DbSet<T> _dbSet;
             
        public Repository(ApplicationDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }


        public async Task<T?> GetByIdAsync(long id, params Expression<Func<T ,object>>[] includes)
        {
            IQueryable<T> query = _dbSet;

            if (includes != null)
            {

                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }
            return await query.FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<IEnumerable<T>> GetAllAsync(int page = 1, int pageSize = 10, params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _dbSet;
            if (includes != null)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }
            return await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        }


        public async Task<T> AddAsync(T entity)
        {
            var result = await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<T> UpdateAsync(T entity)
        {
            var result = _dbSet.Update(entity);
            await _context.SaveChangesAsync();
            return result.Entity;
        }


        public async Task<bool> DeleteAsync(T entity)
        {
            _dbSet.Remove(entity);
            return await _context.SaveChangesAsync() > 0;
        }

        public Task<int> CountAsync()
        {
            return _dbSet.CountAsync();
        }
    }
}
