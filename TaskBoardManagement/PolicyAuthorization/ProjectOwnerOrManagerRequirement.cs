using Microsoft.AspNetCore.Authorization;

namespace TaskBoardManagement.PolicyAuthorization
{
    public class ProjectOwnerOrManagerRequirement : IAuthorizationRequirement
    {
        // Marker class, no properties needed for now
    }
}