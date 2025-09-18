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
    public class TagsController : ControllerBase
    {
        private readonly ITagRepository _tagRepo;
        private readonly IMapper _mapper;

        public TagsController(ITagRepository tagRepo, IMapper mapper)
        {
            _tagRepo = tagRepo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<List<TagDto>>> GetAll()
        {
            var tags = await _tagRepo.GetAllAsync();
            var dto = _mapper.Map<List<TagDto>>(tags);
            return Ok(dto);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<TagDto>> GetById(Guid id)
        {
            var tag = await _tagRepo.GetByIdAsync(id);
            if (tag == null) return NotFound();

            var dto = _mapper.Map<TagDto>(tag);
            return Ok(dto);
        }

        [HttpPost]
        [Authorize(Roles = "Admin, Manager")]

        public async Task<ActionResult<TagDto>> Create(CreateTagDto dto)
        {
            var tag = _mapper.Map<Tag>(dto);
            tag.Id = Guid.NewGuid();

            var created = await _tagRepo.CreateAsync(tag);
            var result = _mapper.Map<TagDto>(created);

            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Admin, Manager")]

        public async Task<ActionResult<TagDto>> Update(Guid id, UpdateTagDto dto)
        {
            var existing = await _tagRepo.GetByIdAsync(id);
            if (existing == null) return NotFound();

            _mapper.Map(dto, existing); // map DTO into existing entity
            var updated = await _tagRepo.UpdateAsync(existing);

            var result = _mapper.Map<TagDto>(updated);
            return Ok(result);
        }

        
        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Admin, Manager")]

        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _tagRepo.DeleteAsync(id);
            if (deleted == null) return NotFound();

            var dto = _mapper.Map<TagDto>(deleted);
            return Ok(dto); // 👈 return deleted item instead of NoContent
        }

    }

}
