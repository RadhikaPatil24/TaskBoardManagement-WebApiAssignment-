using System.ComponentModel.DataAnnotations;

namespace TaskBoardManagement.Models.DTOs
{
    public class UpdateProjectMemberDto
    {
        public Guid ProjectId { get; set; }
        public Guid UserId { get; set; }
        public Guid NewUserId { get; set; }


    }
}
