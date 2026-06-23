using TestCqrs.Dtos;

namespace TestCqrs.Services
{
    public interface IUserService
    {
        Task<IEnumerable<UserDto>> GetAllAsync();
        Task<UserDto> GetByIdAsync(int id);
        Task<UserDto> AddAsync(UserDto userDto);
        Task<bool> DeleteAsync(int id);
        Task<bool> UpdateAsync(int id , UserDto userDto);
    }
}