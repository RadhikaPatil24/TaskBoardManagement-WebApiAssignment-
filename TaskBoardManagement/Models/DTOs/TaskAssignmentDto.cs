namespace TaskBoardManagement.Models.DTOs
{
    public class TaskAssignmentDto
    {
        public Guid Id { get; set; }
        public Guid TaskItemId { get; set; }
        public Guid AssignedToUserId { get; set; }
        public Guid AssignedByUserId { get; set; }
        public DateTime AssignedAt { get; set; }
        public string? Comment { get; set; }

        // Optional: nested objects for details
        public string TaskItemTitle { get; set; } = default!;
        public string AssignedToUserEmail { get; set; } = default!;
        public string AssignedByUserEmail { get; set; } = default!;
    }
}
