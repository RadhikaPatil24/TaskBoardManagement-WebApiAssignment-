using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskBoardManagement.Models.DTOs;
using TaskBoardManagement.Repositories;

namespace TaskBoardManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TaskTagsController : ControllerBase
    {
        private readonly ITaskTagRepository repository;
        private readonly IMapper mapper;

        public TaskTagsController(ITaskTagRepository repository, IMapper mapper)
        {
            this.repository = repository;
            this.mapper = mapper;
        }

        // GET: api/tasktags
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var taskTags = await repository.GetAllAsync();
            var dtos = mapper.Map<IEnumerable<TaskTagDto>>(taskTags);
            return Ok(dtos);
        }

        // GET: api/tasktags/{taskItemId}/{tagId}
        [HttpGet("{taskItemId:guid}/{tagId:guid}")]
        public async Task<IActionResult> GetById(Guid taskItemId, Guid tagId)
        {
            var taskTag = await repository.GetByIdAsync(taskItemId, tagId);
            if (taskTag == null) return NotFound();

            return Ok(mapper.Map<TaskTagDto>(taskTag));
        }

        // POST: api/tasktags
        [HttpPost]
        [Authorize(Roles = "Admin, Manager")]

        public async Task<IActionResult> Create([FromBody] CreateTaskTagDto dto)
        {
            var taskTag = mapper.Map<TaskTag>(dto);
            var created = await repository.CreateAsync(taskTag);
            var result = mapper.Map<TaskTagDto>(created);

            return CreatedAtAction(nameof(GetById),
                new { taskItemId = result.TaskItemId, tagId = result.TagId }, result);
        }

        [HttpPut("{taskItemId:guid}/{tagId:guid}")]
        [Authorize(Roles = "Admin, Manager")]

        public async Task<IActionResult> Update(Guid taskItemId, Guid tagId, [FromBody] UpdateTaskTagDto dto)
        {
            var updated = await repository.UpdateAsync(taskItemId, tagId, dto.NewTagId);
            if (updated == null) return NotFound();

            return Ok(mapper.Map<TaskTagDto>(updated));
        }

        // DELETE: api/tasktags/{taskItemId}/{tagId}
        [HttpDelete("{taskItemId:guid}/{tagId:guid}")]
        [Authorize(Roles = "Admin, Manager")]

        public async Task<IActionResult> Delete(Guid taskItemId, Guid tagId)
        {
            var deleted = await repository.DeleteAsync(taskItemId, tagId);
            if (deleted == null) return NotFound();

            return Ok(deleted);
        }
    }
}
