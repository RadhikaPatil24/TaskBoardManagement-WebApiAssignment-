using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using TaskBoardManagement.Models.Domain;
using TaskBoardManagement.Models.DTOs;
using TaskBoardManagement.Repositories;

namespace TaskBoardManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TaskItemsController : ControllerBase
    {
        private readonly ITaskItemRepository _repo;
        private readonly IMapper _mapper;

        public TaskItemsController(ITaskItemRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<List<TaskItemDto>>> GetAll()
        {
            var tasks = await _repo.GetAllAsync();
            return Ok(_mapper.Map<List<TaskItemDto>>(tasks));
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<TaskItemDto>> GetById(Guid id)
        {
            var task = await _repo.GetByIdAsync(id);
            if (task == null) return NotFound();
            return Ok(_mapper.Map<TaskItemDto>(task));
        }

        [HttpPost]
        [Authorize(Roles = "Admin, Manager")]

        public async Task<ActionResult<TaskItemDto>> Create(CreateTaskItemDto dto)
        {
            var task = _mapper.Map<TaskItem>(dto);
            var created = await _repo.CreateAsync(task);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, _mapper.Map<TaskItemDto>(created));
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Admin, Manager")]

        public async Task<ActionResult<TaskItemDto>> Update(Guid id, UpdateTaskItemDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();

            _mapper.Map(dto, existing);
            var updated = await _repo.UpdateAsync(existing);
            return Ok(_mapper.Map<TaskItemDto>(updated));
        }

        [HttpPatch("{id:guid}")]
        [Authorize(Roles = "Admin, Manager")]

        public async Task<ActionResult<TaskItemDto>> Patch(Guid id, [FromBody] PatchTaskItemDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();

            // Only update fields that are provided
            if (dto.Title is not null) existing.Title = dto.Title;
            if (dto.Description is not null) existing.Description = dto.Description;
            if (dto.AssignedToUserId.HasValue) existing.AssignedToUserId = dto.AssignedToUserId;
            if (dto.Status.HasValue) existing.Status = dto.Status.Value;
            if (dto.Priority.HasValue) existing.Priority = dto.Priority.Value;

            var updated = await _repo.UpdateAsync(existing);

            return Ok(_mapper.Map<TaskItemDto>(updated));
        }


        [Authorize(Roles = "Admin, Manager")]

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _repo.DeleteAsync(id);
            if (deleted == null) return NotFound();

            var dto = _mapper.Map<TaskItemDto>(deleted);
            return Ok(dto); // 👈 return the deleted record
        }

    }
}
