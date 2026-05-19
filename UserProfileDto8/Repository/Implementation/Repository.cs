using Microsoft.EntityFrameworkCore;
using UserProfileDto8.Data;
using UserProfileDto8.Repository.Definition;

namespace UserProfileDto8.Repository.Implementation
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly ApplictionDbContext _context;

        public Repository(ApplictionDbContext context)
        {
            _context = context;
        }

        public async Task<T> Add(T entity)
        {
            _context.Set<T>().Add(entity);
            await SaveAndChangeAsync();
            return entity;
        }

        public async Task<bool> Delete(T entity)
        {
            _context.Set<T>().Remove( entity);
            return await SaveAndChangeAsync();
        }

        public async Task<List<T>> GetAllAsync(
            int page = 1,
            int pageSize = 10)
        {
            return await _context.Set<T>()
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<T> GetById(int id)
        {
            return await _context.Set<T>().FindAsync(id);
        }
        public async Task<T> Update(T entity)
        {
            _context.Set<T>().Update(entity);
            await SaveAndChangeAsync();
            return entity;
        }
        public async Task<bool> SaveAndChangeAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        } 
    }
}
