using System.Net.Http.Headers;
using UserProfileDto8.Entity;
using UserProfileDto8.Repository.Definition;
using UserProfileDto8.Service.Definition;

namespace UserProfileDto8.Service.Implementation
{
    public class UserService : IUserService
    {
       private readonly IRepository<User> _Repository;
        public UserService(IRepository<User> Repository)
        {
            _Repository = Repository;
        }
        
        public async Task<List<User>> GetAllAsync(int page = 1, int pageSize = 10)
        {
            return await _Repository.GetAllAsync(page, pageSize);
        }

        public async Task<User> GetById(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Invalid user ID.");
            }
            return await _Repository.GetById(id);
        }
        public async Task<User> Add(User user)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user));
            }
            return await _Repository.Add(user);
        }
        public async Task<User> Update(User user)
        {
            if (user == null || user.Id <= 0)
            {
                throw new ArgumentException("Invalid user data.");
            }
            return await _Repository.Update(user);
        }
        public async Task<bool> Delete(User user)
        {
            if (user == null || user.Id <= 0)
            {
                throw new ArgumentException("Invalid user data.");
            }
            return await _Repository.Delete(user);
        }

    }
}
