using Microsoft.EntityFrameworkCore;
using TaskBoardManagement.Data;
using TaskBoardManagement.Models.Domain;

namespace TaskBoardManagement.Repositories
{
    public class ProjectMemberRepository : IProjectMemberRepository
    {
        private readonly AppDbContext _context;

        public ProjectMemberRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProjectMember>> GetAllAsync()
        {
            return await _context.ProjectMembers
                                 .Include(pm => pm.Project)
                                 .Include(pm => pm.User)
                                 .ToListAsync();
        }

        public async Task<ProjectMember?> GetByIdAsync(Guid projectId, Guid userId)
        {
            return await _context.ProjectMembers
                                 .Include(pm => pm.Project)
                                 .Include(pm => pm.User)
                                 .FirstOrDefaultAsync(pm => pm.ProjectId == projectId && pm.UserId == userId);
        }

        public async Task<ProjectMember> CreateAsync(ProjectMember member)
        {
            _context.ProjectMembers.Add(member);
            await _context.SaveChangesAsync();
            return member;
        }

        public async Task<ProjectMember?> UpdateAsync(Guid projectId, Guid oldUserId, Guid newUserId)
        {
            // 1. Find existing assignment
            var existing = await GetByIdAsync(projectId, oldUserId);
            if (existing == null) return null;

            // 2. Prevent duplicate assignment
            var alreadyExists = await _context.ProjectMembers
                .AnyAsync(pm => pm.ProjectId == projectId && pm.UserId == newUserId);

            if (alreadyExists)
                throw new InvalidOperationException("The new user is already assigned to this project.");

            // 3. Remove old
            _context.ProjectMembers.Remove(existing);

            // 4. Add new
            var newMember = new ProjectMember
            {
                ProjectId = projectId,
                UserId = newUserId
            };

            _context.ProjectMembers.Add(newMember);

            // 5. Save changes (atomic in a single transaction)
            await _context.SaveChangesAsync();

            return newMember;
        }


        public async Task<ProjectMember?> DeleteAsync(Guid projectId, Guid userId)
        {
            var member = await GetByIdAsync(projectId, userId);
            if (member == null) return null;

            _context.ProjectMembers.Remove(member);
            await _context.SaveChangesAsync();
            return member;
        }
    }
}
