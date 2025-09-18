using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskBoardManagement.Models.DTOs;
using TaskBoardManagement.Repositories;

namespace TaskBoardManagement.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TaskAssignmentsController : ControllerBase
    {
        private readonly ITaskAssignmentRepository _repo;
        private readonly IMapper _mapper;

        public TaskAssignmentsController(ITaskAssignmentRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var assignments = await _repo.GetAllAsync();
            var dto = _mapper.Map<IEnumerable<TaskAssignmentDto>>(assignments);
            return Ok(dto);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var assignment = await _repo.GetByIdAsync(id);
            if (assignment == null) return NotFound();

            var dto = _mapper.Map<TaskAssignmentDto>(assignment);
            return Ok(dto);
        }

        [HttpPost]
        [Authorize(Roles = "Admin, Manager")]
        public async Task<IActionResult> Create([FromBody] CreateTaskAssignmentDto dto)
        {
            var assignment = _mapper.Map<TaskAssignment>(dto);
            // AssignedByUserId: get from logged-in user

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null) throw new UnauthorizedAccessException("UserId claim missing");

            assignment.AssignedByUserId = Guid.Parse(userIdClaim);
            

            var created = await _repo.CreateAsync(assignment);
            var resultDto = _mapper.Map<TaskAssignmentDto>(created);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, resultDto);
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Admin, Manager")]
        public async Task<IActionResult> Update(Guid id, [FromBody] CreateTaskAssignmentDto dto)
        {
            var assignment = _mapper.Map<TaskAssignment>(dto);
            assignment.Id = id;

            var updated = await _repo.UpdateAsync(assignment);
            if (updated == null) return NotFound();

            var resultDto = _mapper.Map<TaskAssignmentDto>(updated);
            return Ok(resultDto);
        }

        [HttpPatch("{id:guid}")]
        [Authorize(Roles = "Admin, Manager")]

        public async Task<IActionResult> Patch(Guid id, [FromBody] PatchTaskAssignmentDto dto)
        {
            var assignment = await _repo.GetByIdAsync(id);
            if (assignment == null) return NotFound();

            // Apply only provided fields
            if (dto.TaskItemId.HasValue)
                assignment.TaskItemId = dto.TaskItemId.Value;

            if (dto.AssignedToUserId.HasValue)
                assignment.AssignedToUserId = dto.AssignedToUserId.Value;

            if (dto.Comment is not null)
                assignment.Comment = dto.Comment;

            var updated = await _repo.UpdateAsync(assignment);
            var resultDto = _mapper.Map<TaskAssignmentDto>(updated);

            return Ok(resultDto);
        }


        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Admin, Manager")]

        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _repo.DeleteAsync(id);
            if (deleted == null) return NotFound();

            var dto = _mapper.Map<TaskAssignmentDto>(deleted);
            return Ok(dto); // 👈 return the deleted record
        }
    }
}
