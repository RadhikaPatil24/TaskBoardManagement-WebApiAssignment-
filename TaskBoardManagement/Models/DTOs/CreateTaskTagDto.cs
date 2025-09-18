namespace TaskBoardManagement.Models.DTOs
{
    public class CreateTaskTagDto
    {
        public Guid TaskItemId { get; set; }
        public Guid TagId { get; set; }
    }
}
