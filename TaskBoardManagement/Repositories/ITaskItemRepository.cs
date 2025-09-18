using TaskBoardManagement.Models.Domain;

namespace TaskBoardManagement.Repositories
{
    public interface ITaskItemRepository
    {
        Task<List<TaskItem>> GetAllAsync();
        Task<TaskItem?> GetByIdAsync(Guid id);
        Task<TaskItem> CreateAsync(TaskItem task);
        Task<TaskItem?> UpdateAsync(TaskItem task);
        Task<TaskItem?> DeleteAsync(Guid id);

    }
}
