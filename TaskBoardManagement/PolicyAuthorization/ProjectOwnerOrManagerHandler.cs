using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using TaskBoardManagement.PolicyAuthorization;
using TaskBoardManagement.Repositories;

public class ProjectOwnerOrManagerHandler : AuthorizationHandler<ProjectOwnerOrManagerRequirement>
{
    private readonly IProjectRepository _projectRepository;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<ProjectOwnerOrManagerHandler> _logger;

    public ProjectOwnerOrManagerHandler(
        IProjectRepository projectRepository,
        IHttpContextAccessor httpContextAccessor,
        ILogger<ProjectOwnerOrManagerHandler> logger)
    {
        _projectRepository = projectRepository;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        ProjectOwnerOrManagerRequirement requirement)
    {
        // 1️⃣ Get user ID from claims
        var userIdClaim = context.User.FindFirst("sub")?.Value
                          ?? context.User.FindFirst("nameidentifier")?.Value
                          ?? context.User.FindFirst("userId")?.Value;

        if (string.IsNullOrEmpty(userIdClaim))
        {
            _logger.LogWarning("Authorization failed: No userId claim found.");
            return;
        }

        if (!Guid.TryParse(userIdClaim, out var currentUserId))
        {
            _logger.LogWarning("Authorization failed: userId claim is not a valid GUID. Value: {UserIdClaim}", userIdClaim);
            return;
        }

        // 2️⃣ Get project id from route
        var routeData = _httpContextAccessor.HttpContext?.GetRouteData();
        var projectIdString = routeData?.Values["id"]?.ToString();

        if (!Guid.TryParse(projectIdString, out var projectId))
        {
            _logger.LogWarning("Authorization failed: route parameter 'id' is missing or invalid. Value: {ProjectIdString}", projectIdString);
            return;
        }

        // 3️⃣ Get project from repository
        var project = await _projectRepository.GetByIdAsync(projectId);
        if (project == null)
        {
            _logger.LogWarning("Authorization failed: Project not found. ProjectId: {ProjectId}", projectId);
            return;
        }

        // 4️⃣ Succeed if Admin or Manager
        if (context.User.IsInRole("Admin") || context.User.IsInRole("Manager"))
        {
            _logger.LogInformation("Authorization succeeded: user is Admin or Manager. UserId: {UserId}", currentUserId);
            context.Succeed(requirement);
            return;
        }

        // 5️⃣ Succeed if Project Owner
        if (project.OwnerId == currentUserId)
        {
            _logger.LogInformation("Authorization succeeded: user is project owner. UserId: {UserId}, ProjectId: {ProjectId}", currentUserId, projectId);
            context.Succeed(requirement);
            return;
        }

        // 6️⃣ Fail otherwise
        _logger.LogWarning("Authorization failed: user is neither project owner nor Admin/Manager. UserId: {UserId}, ProjectId: {ProjectId}", currentUserId, projectId);
    }
}
