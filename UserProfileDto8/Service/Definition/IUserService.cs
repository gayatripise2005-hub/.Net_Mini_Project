using UserProfileDto8.DTO;
using UserProfileDto8.Entity;

namespace UserProfileDto8.Service.Definition
{
    public interface IUserService
    {
        Task<List<User>> GetAllAsync
            (int page = 1, int pageSize = 10);

        Task<User> GetById(int id);
        Task<User> Add(User user);
        Task<User> Update(User user);
        Task<bool> Delete(User user);
    }
}
