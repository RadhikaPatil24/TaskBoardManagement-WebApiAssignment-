using System.ComponentModel.DataAnnotations;

namespace TaskBoardManagement.Models.DTOs
{
    public class PatchUserDto
    {
        public string? Email { get; set; } = default!;
        public int? RoleId { get; set; }
    }
}
