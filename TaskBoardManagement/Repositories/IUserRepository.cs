using TaskBoardManagement.Models.Domain;

namespace TaskBoardManagement.Repositories
{
   
        public interface IUserRepository
        {
            Task<IEnumerable<User>> GetAllAsync(int pageNumber, int pageSize, string sortOrder);
            Task<User?> GetByIdAsync(Guid id);
            Task<User> AddAsync(User user);
            Task<User?> UpdateAsync(User user);
            Task<User?> DeleteAsync(Guid id);
        }
    
}
