using BAMS.Domain.Entities;
using Microsoft.AspNetCore.Authorization;


namespace BAMS.Application.Authorization
{
    public sealed class PermissionRequirement : IAuthorizationRequirement
    {
        public Permission Permission { get; }

        public PermissionRequirement(Permission permission) => Permission = permission;
        
    }
}
