using System.ComponentModel.DataAnnotations;

namespace TaskBoardManagement.Models.DTOs
{
    public class CreateTagDto
    {
        [Required(ErrorMessage = "Tag name is required")]
        public string Name { get; set; } = default!;
        public string? ColorHex { get; set; }
    }
}
