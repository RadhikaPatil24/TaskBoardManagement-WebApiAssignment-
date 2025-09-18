using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskBoardManagement.Data;
using TaskBoardManagement.Models.Domain;
using TaskBoardManagement.Models.DTOs;
using TaskBoardManagement.Repositories;

namespace TaskBoardManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // ✅ Require JWT token for all endpoints
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _userRepo;
        private readonly AppDbContext dbContext;

        public UsersController(IUserRepository userRepo, AppDbContext dbContext)
        {
            this.dbContext = dbContext;
            _userRepo = userRepo;
        }

        // ✅ Any authenticated user can view users
        // ✅ Any authenticated user can view users
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetUsers(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string sortOrder = "asc") // default ascending
        {
            if (pageNumber <= 0) pageNumber = 1;
            if (pageSize <= 0) pageSize = 10;

            var users = await _userRepo.GetAllAsync(pageNumber, pageSize, sortOrder);

            var dtos = users.Select(u => new UserDto
            {
                Id = u.Id,
                Email = u.Email,
                RoleId = u.RoleId,
                RoleName = u.Role.Name
            });

            return Ok(dtos);
        }



        // ✅ Any authenticated user can view a single user
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<UserDto>> GetUser(Guid id)
        {
            var user = await _userRepo.GetByIdAsync(id);
            if (user == null) return NotFound();

            return new UserDto
            {
                Id = user.Id,
                Email = user.Email,
                RoleId = user.RoleId,
                RoleName = user.Role.Name
            };
        }

        // ✅ Only Admins can create users
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<UserDto>> CreateUser(CreateUserDto dto)
        {
            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = dto.Email,
                PasswordHash = dto.Password, // ⚠️ will hash later
                RoleId = (int)dto.RoleId
            };

            var createdUser = await _userRepo.AddAsync(user);

            if (createdUser == null)
            {
                return BadRequest($"Invalid RoleId {dto.RoleId}. Allowed values are Admin=1, Manager=2, Developer=3.");
            }

            var result = new UserDto
            {
                Id = createdUser.Id,
                Email = createdUser.Email,
                RoleId = createdUser.RoleId,
                RoleName = createdUser.Role?.Name ?? ""
            };

            return CreatedAtAction(nameof(GetUser), new { id = createdUser.Id }, result);
        }

        // ✅ Only Admins can update users
        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateUser(Guid id, UpdateUserDto dto)
        {
            var user = await _userRepo.GetByIdAsync(id);
            if (user == null) return NotFound();

            user.Email = dto.Email;
            user.RoleId = dto.RoleId;

            await _userRepo.UpdateAsync(user);
            return NoContent();
        }

        [HttpPatch("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> PatchUser(Guid id, PatchUserDto dto)
        {
            var user = await _userRepo.GetByIdAsync(id);
            if (user == null) return NotFound();

            // Apply only the provided fields
            if (dto.Email is not null) user.Email = dto.Email;
            if (dto.RoleId.HasValue) user.RoleId = dto.RoleId.Value;

            var updated = await _userRepo.UpdateAsync(user);

            var result = new UserDto
            {
                Id = updated!.Id,
                Email = updated.Email,
                RoleId = updated.RoleId,
                RoleName = updated.Role?.Name ?? ""
            };

            return Ok(result);
        }


        // ✅ Only Admins can delete users
        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteUser(Guid id)
        {
            var deletedUser = await _userRepo.DeleteAsync(id);

            if (deletedUser == null)
            {
                return NotFound();
            }

            var dto = new UserDto
            {
                Id = deletedUser.Id,
                Email = deletedUser.Email,
                RoleId = deletedUser.RoleId,
                RoleName = deletedUser.Role?.Name ?? ""
            };

            return Ok(dto); // return deleted data
        }
    }
}
