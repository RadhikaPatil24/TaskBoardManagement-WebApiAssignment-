using TaskBoardManagement.Models.Domain;

namespace TaskBoardManagement.Repositories
{
    public interface IProjectRepository
    {
        Task<IEnumerable<Project>> GetAllAsync();
        Task<Project?> GetByIdAsync(Guid id);
        Task<Project> CreateAsync(Project project);
        Task<Project?> UpdateAsync(Guid id, Project project);
        Task<Project?> DeleteAsync(Guid id);
    }
}
