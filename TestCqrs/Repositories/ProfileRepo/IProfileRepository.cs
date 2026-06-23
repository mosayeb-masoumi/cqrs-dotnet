using TestCqrs.Entities;

namespace TestCqrs.Repositories.ProfileRepo
{
    public interface IProfileRepository
    {
        Task<IEnumerable<ProfileEntity>> GetAllAsync();
        Task<ProfileEntity?> GetByIdAsync(int id);
        Task<ProfileEntity?> AddAsync(ProfileEntity profileEntity);
        Task<bool> DeleteAsync(int id);
        Task<bool> UpdateAsync(int id , ProfileEntity profileEntity);
    }
}