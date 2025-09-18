using Microsoft.EntityFrameworkCore;
using TaskBoardManagement.Data;
using TaskBoardManagement.Models.Domain;

namespace TaskBoardManagement.Repositories
{
    public class TaskItemRepository : ITaskItemRepository
    {
        private readonly AppDbContext _context;

        public TaskItemRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<TaskItem>> GetAllAsync()
        {
            return await _context.TaskItems
                .Include(t => t.Project)
                .Include(t => t.AssignedToUser)
                .Include(t => t.TaskTags)
                .ToListAsync();
        }

        public async Task<TaskItem?> GetByIdAsync(Guid id)
        {
            return await _context.TaskItems
                .Include(t => t.Project)
                .Include(t => t.AssignedToUser)
                .Include(t => t.TaskTags)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<TaskItem> CreateAsync(TaskItem task)
        {
            _context.TaskItems.Add(task);
            await _context.SaveChangesAsync();
            return task;
        }

        public async Task<TaskItem?> UpdateAsync(TaskItem task)
        {
            var existing = await _context.TaskItems.FindAsync(task.Id);
            if (existing == null) return null;

            _context.Entry(existing).CurrentValues.SetValues(task);
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<TaskItem?> DeleteAsync(Guid id)
        {
            var task = await _context.TaskItems.FindAsync(id);
            if (task == null) return null;

            _context.TaskItems.Remove(task);
            await _context.SaveChangesAsync();
            return task; // 👈 return deleted item
        }
    }
}

