using global::TaskBoardManagement.Data;
using global::TaskBoardManagement.Models.Domain;
using Microsoft.EntityFrameworkCore;
using TaskBoardManagement.Data;
using TaskBoardManagement.Models;
namespace TaskBoardManagement.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;
        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<User>> GetAllAsync(int pageNumber, int pageSize, string sortOrder)
        {
            var query = _context.Users
                .Include(u => u.Role)
                .AsNoTracking();

            // Sorting by RoleId
            query = sortOrder.ToLower() == "desc"
                ? query.OrderByDescending(u => u.RoleId)
                : query.OrderBy(u => u.RoleId); // default ascending

            return await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<User?> GetByIdAsync(Guid id)
        {

            return await _context.Users
                .Include(u => u.Role)
                .Include(u => u.Profile)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<User?> AddAsync(User user)
        {
            // ✅ Ensure role exists before inserting
            var roleExists = await _context.Roles.AnyAsync(r => r.Id == user.RoleId);
            if (!roleExists)
            {
                return null; // invalid RoleId
            }
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.PasswordHash);

            _context.Users.Add(user);

            // ✅ Auto-create empty profile
            var profile = new UserProfile
            {
                UserId = user.Id,
                FullName = string.Empty,
                Phone = null,
                Address = null
            };
            _context.UserProfiles.Add(profile);

            await _context.SaveChangesAsync();
            return user;
        }



        public async Task<User?> UpdateAsync(User user)
        {
            if (!_context.Users.Any(u => u.Id == user.Id))
            {
                return null;
            }

            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return user;
        }

        // Updated DeleteAsync to return User instead of bool
        public async Task<User?> DeleteAsync(Guid id)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .Include(u => u.Profile)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
            {
                return null;
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return user;
        }
    }

}
