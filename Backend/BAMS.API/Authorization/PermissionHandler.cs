using BAMS.Application.Authorization;
using BAMS.Domain.Enums;
using BAMS.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using BAMS.Application.Interfaces.Servicies;
using BAMS.Application.Interfaces.Services;

namespace BAMS.API.Authorization
{
    public sealed class PermissionHandler : AuthorizationHandler<PermissionRequirement>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IRolePermissionService _rolePermissionsService;

        public PermissionHandler(IHttpContextAccessor httpContextAccessor,IRolePermissionService rolePermissionsService)
        {
            _httpContextAccessor = httpContextAccessor;
            _rolePermissionsService = rolePermissionsService;
        }

        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context,PermissionRequirement requirement)
        {
          
            if (context.User.IsInRole(enRoles.Admin.ToString()))
            {
                    context.Succeed(requirement);
                    return;
            }

            string? role = context.User.FindFirst(ClaimTypes.Role)?.Value;

            if (role== null)
                return;

            var exist = await _rolePermissionsService.GetPermissionAsync(role, requirement.Permission.Module.ToString(), requirement.Permission.Action.ToString());

            if (exist.FullControl&&exist!=null)
                context.Succeed(requirement);


        }

     
   
    }

    
}
