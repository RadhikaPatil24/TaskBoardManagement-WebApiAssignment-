using System.ComponentModel.DataAnnotations;

namespace TaskBoardManagement.Models.DTOs
{
    public class CreateProjectDto
    {
        [Required(ErrorMessage = "Project name is required")]
        public string Name { get; set; } = default!;

        public string? Description { get; set; }

        [Required(ErrorMessage = "OwnerId is required")]
        public Guid OwnerId { get; set; }
    }
}
