namespace TaskBoardManagement.Models.DTOs
{
    public class CreateTaskAssignmentDto
    {
        public Guid TaskItemId { get; set; }
        public Guid AssignedToUserId { get; set; }
        public string? Comment { get; set; }
    }
}
