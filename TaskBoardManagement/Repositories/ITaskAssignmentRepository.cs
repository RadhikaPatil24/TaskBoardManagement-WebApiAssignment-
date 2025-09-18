namespace TaskBoardManagement.Repositories
{
    public interface ITaskAssignmentRepository
    {
        Task<IEnumerable<TaskAssignment>> GetAllAsync();
        Task<TaskAssignment?> GetByIdAsync(Guid id);
        Task<TaskAssignment> CreateAsync(TaskAssignment assignment);
        Task<TaskAssignment?> UpdateAsync(TaskAssignment assignment);
        Task<TaskAssignment?> DeleteAsync(Guid id);
    }
}
