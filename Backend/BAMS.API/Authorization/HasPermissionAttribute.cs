using BAMS.Core.Enums;
using Microsoft.AspNetCore.Authorization;

namespace BAMS.API.Authorization
{
    public class HasPermissionAttribute :AuthorizeAttribute
    {
        public HasPermissionAttribute(PermissionModules module,PermissionAction action)  => Policy=$"{module}.{action}";
        
    }
}
