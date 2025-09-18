using System.ComponentModel.DataAnnotations;

namespace TaskBoardManagement.Models.DTOs
{
    public class CreateProjectMemberDto
    {
        [Required(ErrorMessage = "ProjectId is required.")]
        public Guid ProjectId { get; set; }

        [Required(ErrorMessage = "UserId is required.")]
        public Guid UserId { get; set; }
    }

}
