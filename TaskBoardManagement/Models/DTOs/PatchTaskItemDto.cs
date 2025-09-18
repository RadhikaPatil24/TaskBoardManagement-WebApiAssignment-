using TaskBoardManagement.Enums;

namespace TaskBoardManagement.Models.DTOs
{
    public class PatchTaskItemDto
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public Guid? AssignedToUserId { get; set; }
        public Enums.TaskStatus? Status { get; set; }
        public TaskPriority? Priority { get; set; }
    }
}
