using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using TaskBoardManagement.Models.Domain;
using TaskBoardManagement.Models.DTOs;
using TaskBoardManagement.Repositories;

namespace TaskBoardManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserProfileController : ControllerBase
    {
        private readonly IUserProfileRepository _profileRepo;

        public UserProfileController(IUserProfileRepository profileRepo)
        {
            _profileRepo = profileRepo;
        }

        // ✅ Get logged-in user's profile
        [HttpGet("me")]
        public async Task<IActionResult> GetMyProfile()
        {
            // ⚠️ For now, simulate userId until we add JWT claims later
            var userId = GetLoggedInUserId();
           

            var profile = await _profileRepo.GetByUserIdAsync(userId);
            if (profile == null) return NotFound();

            var dto = new UserProfileDto
            {
                UserId = profile.UserId,
                FullName = profile.FullName,
                Phone = profile.Phone,
                Address = profile.Address
            };

            return Ok(dto);
        }

        // ✅ Update logged-in user's profile
        [HttpPut("me")]
        public async Task<IActionResult> UpdateMyProfile([FromBody] UpdateUserProfileDto dto)
        {
            var userId = GetLoggedInUserId();

            var profile = new UserProfile
            {
                UserId = userId,
                FullName = dto.FullName,
                Phone = dto.Phone,
                Address = dto.Address
            };

            var updated = await _profileRepo.UpdateAsync(profile);
            if (updated == null) return NotFound();

            var result = new UserProfileDto
            {
                UserId = updated.UserId,
                FullName = updated.FullName,
                Phone = updated.Phone,
                Address = updated.Address
            };

            return Ok(result);
        }
        [HttpPatch("{id:guid}")]
        //[Authorize(Roles = "Admin,Manager")] // only Admin or Manager can update others
        public async Task<IActionResult> PatchUserProfile(Guid id, PatchUserProfileDto dto)
        {
            var profile = await _profileRepo.GetByUserIdAsync(id);
            if (profile == null) return NotFound();

            // Apply only the provided fields
            if (dto.FullName is not null) profile.FullName = dto.FullName;
            if (dto.Phone is not null) profile.Phone = dto.Phone;
            if (dto.Address is not null) profile.Address = dto.Address;

            var updated = await _profileRepo.UpdateAsync(profile);

            var result = new UserProfileDto
            {
                UserId = updated!.UserId,
                FullName = updated.FullName,
                Phone = updated.Phone,
                Address = updated.Address
            };

            return Ok(result);
        }


        // 🔹 Temporary helper until we hook JWT auth
        private Guid GetLoggedInUserId()
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim))
                throw new UnauthorizedAccessException("UserId claim missing in token");

            return Guid.Parse(userIdClaim);
        }
    }
}

