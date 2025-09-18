namespace TaskBoardManagement.Models.DTOs
{
    public class TaskTagDto
    {
        public Guid TaskItemId { get; set; }
        public Guid TagId { get; set; }

        // Optional: you can also expose details if needed
        public string? TaskTitle { get; set; }
        public string? TagName { get; set; }
    }
}
