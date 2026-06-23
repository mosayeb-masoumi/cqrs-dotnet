using TestCqrs.Dtos;

namespace TestCqrs.Services.ProfileService
{
    public interface IProfileService
    {
        Task<IEnumerable<ProfileDto>> GetAllAsync();
        Task<ProfileDto?> GetByIdAsync(int id);
        Task<ProfileDto?> AddAsync(ProfileDto profileDto);
        Task<bool> DeleteAsync(int id);
        Task<bool> UpdateAsync(int id , ProfileDto profileDto);
    }
}