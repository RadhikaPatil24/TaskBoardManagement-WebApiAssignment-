namespace TaskBoardManagement.Repositories
{
    public interface ITaskTagRepository
    {
        Task<IEnumerable<TaskTag>> GetAllAsync();
        Task<TaskTag?> GetByIdAsync(Guid taskItemId, Guid tagId);
        Task<TaskTag> CreateAsync(TaskTag taskTag);
        Task<TaskTag?> UpdateAsync(Guid taskItemId, Guid tagId, Guid newTagId);
        Task<TaskTag?> DeleteAsync(Guid taskItemId, Guid tagId);
    }
}
