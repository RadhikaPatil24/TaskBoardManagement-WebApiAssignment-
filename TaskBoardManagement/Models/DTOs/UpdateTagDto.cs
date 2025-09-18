namespace TaskBoardManagement.Models.DTOs
{
    public class UpdateTagDto
    {
        public string Name { get; set; } = default!;
        public string? ColorHex { get; set; }
    }
}
