using Microsoft.EntityFrameworkCore;
using TaskBoardManagement.Data;

namespace TaskBoardManagement.Repositories
{
    public class TaskAssignmentRepository : ITaskAssignmentRepository
    {
        private readonly AppDbContext _dbContext;

        public TaskAssignmentRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<TaskAssignment>> GetAllAsync()
        {
            return await _dbContext.TaskAssignments
                .AsNoTracking()
                .Include(t => t.TaskItem)
                .Include(t => t.AssignedToUser)
                .Include(t => t.AssignedByUser)
                .ToListAsync();
        }

        public async Task<TaskAssignment?> GetByIdAsync(Guid id)
        {
            return await _dbContext.TaskAssignments
                .AsNoTracking()
                .Include(t => t.TaskItem)
                .Include(t => t.AssignedToUser)
                .Include(t => t.AssignedByUser)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<TaskAssignment> CreateAsync(TaskAssignment assignment)
        {
            assignment.AssignedAt = DateTime.UtcNow;
            _dbContext.TaskAssignments.Add(assignment);
            await _dbContext.SaveChangesAsync();

            // Reload with navigation properties
            await _dbContext.Entry(assignment).Reference(a => a.TaskItem).LoadAsync();
            await _dbContext.Entry(assignment).Reference(a => a.AssignedToUser).LoadAsync();
            await _dbContext.Entry(assignment).Reference(a => a.AssignedByUser).LoadAsync();

            return assignment;
        }


        public async Task<TaskAssignment?> UpdateAsync(TaskAssignment assignment)
        {
            var existing = await _dbContext.TaskAssignments.FindAsync(assignment.Id);
            if (existing == null) return null;

            existing.Comment = assignment.Comment;
            existing.AssignedToUserId = assignment.AssignedToUserId;
            existing.TaskItemId = assignment.TaskItemId;

            await _dbContext.SaveChangesAsync();
            return existing;
        }

        public async Task<TaskAssignment?> DeleteAsync(Guid id)
        {
            var existing = await _dbContext.TaskAssignments
                .Include(t => t.TaskItem)
                .Include(t => t.AssignedToUser)
                .Include(t => t.AssignedByUser)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (existing == null) return null;

            _dbContext.TaskAssignments.Remove(existing);
            await _dbContext.SaveChangesAsync();
            return existing;
        }
    }
}
