using Microsoft.EntityFrameworkCore;
using TaskBoardManagement.Data;

namespace TaskBoardManagement.Repositories
{
    public class TagRepository : ITagRepository
    {
        private readonly AppDbContext _dbContext;

        public TagRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Tag>> GetAllAsync()
        {
            return await _dbContext.Tags
                .Include(t => t.TaskTags)
                .ToListAsync();
        }

        public async Task<Tag?> GetByIdAsync(Guid id)
        {
            return await _dbContext.Tags
                .Include(t => t.TaskTags)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<Tag> CreateAsync(Tag tag)
        {
            _dbContext.Tags.Add(tag);
            await _dbContext.SaveChangesAsync();
            return tag;
        }

        public async Task<Tag?> UpdateAsync(Tag tag)
        {
            var existing = await _dbContext.Tags.FindAsync(tag.Id);
            if (existing == null) return null;

            existing.Name = tag.Name;
            existing.ColorHex = tag.ColorHex;

            await _dbContext.SaveChangesAsync();
            return existing;
        }

        // TagRepository.cs
        public async Task<Tag?> DeleteAsync(Guid id)
        {
            var existing = await _dbContext.Tags.FindAsync(id);
            if (existing == null) return null;

            _dbContext.Tags.Remove(existing);
            await _dbContext.SaveChangesAsync();
            return existing; // 👈 return deleted entity
        }

    }
}
