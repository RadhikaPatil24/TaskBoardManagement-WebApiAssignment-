using TaskBoardManagement.Models.Domain;

namespace TaskBoardManagement.Repositories
{
    public interface IProjectMemberRepository
    {
        Task<IEnumerable<ProjectMember>> GetAllAsync();
        Task<ProjectMember?> GetByIdAsync(Guid projectId, Guid userId);
        Task<ProjectMember> CreateAsync(ProjectMember member);
        Task<ProjectMember?> UpdateAsync(Guid projectId, Guid oldUserId, Guid newUserId);
        Task<ProjectMember?> DeleteAsync(Guid projectId, Guid userId);
    }
}
