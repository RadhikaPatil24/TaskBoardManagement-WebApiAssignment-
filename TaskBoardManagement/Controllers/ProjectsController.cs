using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskBoardManagement.Models.Domain;
using TaskBoardManagement.Models.DTOs;
using TaskBoardManagement.Repositories;

namespace TaskBoardManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectRepository projectRepository;
        private readonly IMapper mapper;

        public ProjectsController(IProjectRepository projectRepository, IMapper mapper)
        {
            this.projectRepository = projectRepository;
            this.mapper = mapper;
        }

        // GET: api/projects
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var projects = await projectRepository.GetAllAsync();
            var projectsDto = mapper.Map<List<ProjectDto>>(projects);
            return Ok(projectsDto);
        }

        // GET: api/projects/{id}
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var project = await projectRepository.GetByIdAsync(id);
            if (project == null) return NotFound();

            var dto = mapper.Map<ProjectDto>(project);
            return Ok(dto);
        }

        // POST: api/projects (only Admin/Manager)
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Create([FromBody] CreateProjectDto dto)
        {
            var project = mapper.Map<Project>(dto);
            project = await projectRepository.CreateAsync(project);

            var result = mapper.Map<ProjectDto>(project);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id:guid}")]
        [Authorize(Policy = "ProjectOwnerOrManager")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProjectDto dto)
        {
            var existingProject = await projectRepository.GetByIdAsync(id);
            if (existingProject == null) return NotFound();

            mapper.Map(dto, existingProject); // map only fields from DTO
            var updated = await projectRepository.UpdateAsync(id, existingProject);

            var result = mapper.Map<ProjectDto>(updated);
            return Ok(result);
        }

        [HttpPatch("{id:guid}")]
        [Authorize(Policy = "ProjectOwnerOrManager")]
        public async Task<IActionResult> Patch(Guid id, [FromBody] PatchProjectDto dto)
        {
            var existingProject = await projectRepository.GetByIdAsync(id);
            if (existingProject == null)
                return NotFound($"Project with Id={id} not found.");

            // Update only provided fields
            if (dto.Name is not null)
                existingProject.Name = dto.Name;

            if (dto.Description is not null)
                existingProject.Description = dto.Description;

            if (dto.OwnerId.HasValue)
                existingProject.OwnerId = dto.OwnerId.Value;

            var updated = await projectRepository.UpdateAsync(id,existingProject);

            var response = new
            {
                updated.Id,
                updated.Name,
                updated.Description,
                updated.OwnerId
            };

            return Ok(response);
        }


        [HttpDelete("{id:guid}")]
        [Authorize(Policy = "ProjectOwnerOrManager")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await projectRepository.DeleteAsync(id);
            if (deleted == null) return NotFound();

            var dto = mapper.Map<ProjectDto>(deleted);
            return Ok(dto); // 👈 return deleted project instead of NoContent
        }

    }
}
