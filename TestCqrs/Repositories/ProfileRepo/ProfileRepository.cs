using Microsoft.EntityFrameworkCore;
using TestCqrs.Data;
using TestCqrs.Entities;

namespace TestCqrs.Repositories.ProfileRepo
{
    public class ProfileRepository : IProfileRepository
    {
        private readonly AppDbContext _context;
        public ProfileRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<ProfileEntity?> AddAsync(ProfileEntity profileEntity)
        {
            try
            {
                _context.Profils.Add(profileEntity);
                await _context.SaveChangesAsync();
                return profileEntity;
            }
            catch
            {
                return null;
            }
             
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var profileDb = await _context.Profils.FindAsync(id);
            if(profileDb == null) return false;
            _context.Profils.Remove(profileDb);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<ProfileEntity>> GetAllAsync()
        {
            return await _context.Profils.ToListAsync();
        }

        public async Task<ProfileEntity?> GetByIdAsync(int id)
        {
            return await _context.Profils.FindAsync(id);
        }

        public async Task<bool> UpdateAsync(int id, ProfileEntity profileEntity)
        {
            var profileDb = await _context.Profils.FindAsync(id);
            if(profileDb == null || profileDb.Id != profileEntity.Id) return false;

            profileDb.Name = profileEntity.Name;
            profileDb.Age = profileEntity.Age;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}