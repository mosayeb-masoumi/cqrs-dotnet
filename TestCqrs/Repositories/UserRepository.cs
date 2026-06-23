using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.EntityFrameworkCore;
using TestCqrs.Data;
using TestCqrs.Entities;

namespace TestCqrs.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;
        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task<User?> GetByIdAsync(int id)
        {
           return await _context.Users.FindAsync(id);
        }
        public async Task<User?> AddAsync(User user)
        {
           _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if(user == null) return false;

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateAsync(int id, User user)
        {
            var userDb = await _context.Users.FindAsync(id);
            if(userDb == null || (userDb.Id != user.Id)) return false;

            userDb!.Name = user.Name;
            userDb.Level = user.Level;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}