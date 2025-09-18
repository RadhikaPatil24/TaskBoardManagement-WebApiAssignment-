using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TaskBoardManagement.Data;
using TaskBoardManagement.Middleware;
using TaskBoardManagement.Models.Domain;

namespace TaskBoardManagement.Repositories
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly AppDbContext dbContext;
        private readonly ILogger<ProjectRepository> logger;

        public ProjectRepository(AppDbContext dbContext, ILogger<ProjectRepository> logger)
        {
            this.dbContext = dbContext;
            this.logger = logger;
        }

        public async Task<IEnumerable<Project>> GetAllAsync()
        {
            logger.LogInformation("Fetching all projects from database");

            var projects = await dbContext.Projects
                .Include(p => p.Owner)
                .Include(p => p.Tasks)
                .Include(p => p.Members)
                .ToListAsync();

            logger.LogDebug("Retrieved {Count} projects", projects.Count);

            return projects;
        }

        public async Task<Project?> GetByIdAsync(Guid id)
        {
            var project = await dbContext.Projects.FindAsync(id);

            if (project == null)
                throw new NotFoundException($"Project with Id {id} not found");

            return project;
        }

        public async Task<Project> CreateAsync(Project project)
        {
            if (string.IsNullOrWhiteSpace(project.Name))
                throw new ValidationException("Project name cannot be empty");

            project.Id = Guid.NewGuid();
            await dbContext.Projects.AddAsync(project);
            await dbContext.SaveChangesAsync();

            return project;
        }

        public async Task<Project?> UpdateAsync(Guid id, Project project)
        {
            logger.LogInformation("Updating project with Id {Id}", id);

            var existing = await dbContext.Projects.FindAsync(id);
            if (existing == null)
            {
                logger.LogWarning("Cannot update. Project with Id {Id} not found", id);
                return null;
            }

            existing.Name = project.Name;
            existing.Description = project.Description;

            await dbContext.SaveChangesAsync();

            logger.LogInformation("Project {Id} updated successfully", id);

            return existing;
        }

        public async Task<Project?> DeleteAsync(Guid id)
        {
            logger.LogInformation("Deleting project with Id {Id}", id);

            var existing = await dbContext.Projects.FindAsync(id);
            if (existing == null)
            {
                logger.LogWarning("Cannot delete. Project with Id {Id} not found", id);
                return null;
            }

            dbContext.Projects.Remove(existing);
            await dbContext.SaveChangesAsync();

            logger.LogInformation("Project {Id} deleted successfully", id);

            return existing;
        }
    }
}
