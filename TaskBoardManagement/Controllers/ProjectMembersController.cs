using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskBoardManagement.Models.Domain;
using TaskBoardManagement.Models.DTOs;
using TaskBoardManagement.Repositories;

namespace TaskBoardManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProjectMembersController : ControllerBase
    {
        private readonly IProjectMemberRepository _repository;
        private readonly IMapper _mapper;

        public ProjectMembersController(IProjectMemberRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var members = await _repository.GetAllAsync();
            var memberDtos = _mapper.Map<IEnumerable<ProjectMemberDto>>(members);
            return Ok(memberDtos);
        }

        [HttpGet("{projectId:guid}/{userId:guid}")]
        public async Task<IActionResult> GetById(Guid projectId, Guid userId)
        {
            var member = await _repository.GetByIdAsync(projectId, userId);
            if (member == null) return NotFound();

            var dto = _mapper.Map<ProjectMemberDto>(member);
            return Ok(dto);
        }

        [HttpPost]
        [Authorize(Roles= "Admin, Manager")]
        public async Task<IActionResult> Create([FromBody] CreateProjectMemberDto dto)
        {
            var member = _mapper.Map<ProjectMember>(dto);
            var created = await _repository.CreateAsync(member);

            var resultDto = _mapper.Map<ProjectMemberDto>(created);
            return CreatedAtAction(nameof(GetById), new { projectId = created.ProjectId, userId = created.UserId }, resultDto);
        }

        [HttpPut]
        [Authorize(Roles = "Admin, Manager")]
        public async Task<IActionResult> Update([FromBody] UpdateProjectMemberDto dto)
        {
            var updated = await _repository.UpdateAsync(dto.ProjectId, dto.UserId, dto.NewUserId);
            if (updated == null)
                return NotFound($"ProjectMember with ProjectId={dto.ProjectId} and UserId={dto.UserId} not found.");

            var response = new
            {
                ProjectId = updated.ProjectId,
                UserId = updated.UserId
            };

            return Ok(response);
        }



        [HttpDelete("{projectId:guid}/{userId:guid}")]
        [Authorize(Roles = "Admin, Manager")]
        public async Task<IActionResult> Delete(Guid projectId, Guid userId)
        {
            // First, get the member
            var existing = await _repository.GetByIdAsync(projectId, userId);
            if (existing == null) return NotFound();

            // Map before deleting (so we still have the details)
            var deletedDto = _mapper.Map<ProjectMemberDto>(existing);

            // Delete from DB
            var deleted = await _repository.DeleteAsync(projectId, userId);
            if (deleted == null) return BadRequest("Could not delete the record");

            // Return deleted record details
            return Ok(deletedDto);
        }
    }
}
