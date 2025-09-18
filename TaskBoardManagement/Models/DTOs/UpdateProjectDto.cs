using System.ComponentModel.DataAnnotations;

namespace TaskBoardManagement.Models.DTOs
{
    public class UpdateProjectDto
    {
        [Required(ErrorMessage = "Project name is required")]
        public string Name { get; set; } = default!;
        public string? Description { get; set; }

    }
}
