using Microsoft.EntityFrameworkCore;
using TodoListAPI4.Data;
using TodoListAPI4.Repository.Definition;

namespace TodoListAPI.Repository.Implementation
{
    public class Repository<T> : IRepository<T>  where T : class
    {
        private readonly ApplicationDbContext _context;

        public Repository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<T>> GetAllAsync(
            int page = 1,int pageSize = 10)
        {
            return await _context.Set<T>()
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<T> GetById(int id)
        {
            return await _context.Set<T>() .FindAsync(id);
        }

      
        public async Task<T> Add(T entity)
        {
            await _context.Set<T>().AddAsync(entity);

            await SaveAndChangesAsync();

            return entity;
        }

      
        public async Task<T> Update(T entity)
        {
            _context.Set<T>().Update(entity);

            await SaveAndChangesAsync();

            return entity;
        }

       
        public async Task<bool> Delete(T entity)
        {
            _context.Set<T>().Remove(entity);

            return await SaveAndChangesAsync();
        }

       
        public async Task<bool> SaveAndChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
