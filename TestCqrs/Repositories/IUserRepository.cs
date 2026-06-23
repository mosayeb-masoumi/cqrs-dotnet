using TestCqrs.Entities;

namespace TestCqrs.Repositories
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetAllAsync();
        Task<User?> GetByIdAsync(int id);
        Task<User?> AddAsync(User user);
        Task<bool> DeleteAsync(int id);
        Task<bool> UpdateAsync(int id , User user);
    }
}