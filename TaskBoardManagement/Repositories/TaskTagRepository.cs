using Microsoft.EntityFrameworkCore;
using TaskBoardManagement.Data;

namespace TaskBoardManagement.Repositories
{
    public class TaskTagRepository : ITaskTagRepository
    {
        private readonly AppDbContext dbContext;

        public TaskTagRepository(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<TaskTag>> GetAllAsync()
        {
            return await dbContext.TaskTags
                .AsNoTracking()
                .Include(tt => tt.TaskItem)
                .Include(tt => tt.Tag)
                .ToListAsync();
        }

        public async Task<TaskTag?> GetByIdAsync(Guid taskItemId, Guid tagId)
        {
            return await dbContext.TaskTags
                .AsNoTracking()
                .Include(tt => tt.TaskItem)
                .Include(tt => tt.Tag)
                .FirstOrDefaultAsync(tt => tt.TaskItemId == taskItemId && tt.TagId == tagId);
        }

        public async Task<TaskTag> CreateAsync(TaskTag taskTag)
        {
            dbContext.TaskTags.Add(taskTag);
            await dbContext.SaveChangesAsync();

            // Explicitly load navigation properties
            await dbContext.Entry(taskTag).Reference(tt => tt.TaskItem).LoadAsync();
            await dbContext.Entry(taskTag).Reference(tt => tt.Tag).LoadAsync();
            return taskTag;
        }

        public async Task<TaskTag?> UpdateAsync(Guid taskItemId, Guid tagId, Guid newTagId)
        {
            var existing = await dbContext.TaskTags
                .FirstOrDefaultAsync(tt => tt.TaskItemId == taskItemId && tt.TagId == tagId);

            if (existing == null) return null;

            // remove old relation
            dbContext.TaskTags.Remove(existing);

            // add new relation
            var updated = new TaskTag
            {
                TaskItemId = taskItemId,
                TagId = newTagId
            };

            dbContext.TaskTags.Add(updated);
            await dbContext.SaveChangesAsync();

            // Explicitly load navigation properties (like CreateAsync)
            await dbContext.Entry(updated).Reference(tt => tt.TaskItem).LoadAsync();
            await dbContext.Entry(updated).Reference(tt => tt.Tag).LoadAsync();

            return updated;
        }

        public async Task<TaskTag?> DeleteAsync(Guid taskItemId, Guid tagId)
        {
            var existing = await dbContext.TaskTags
                .FirstOrDefaultAsync(tt => tt.TaskItemId == taskItemId && tt.TagId == tagId);

            if (existing == null) return null;

            dbContext.TaskTags.Remove(existing);
            await dbContext.SaveChangesAsync();
            return existing;
        }
    }
}
