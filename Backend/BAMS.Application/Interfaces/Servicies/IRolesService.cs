using BAMS.Application.DTOs.Requests.Roles;
using BAMS.Application.DTOs.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAMS.Application.Interfaces.Services
{
    public interface IRolesService
    {
        public Task<List<RoleResponseDto>> GetAllRolesAsync();
        public Task<RoleResponseDto> GetRoleByIdAsync(int roleId);
        public Task<int> AddRoleAsync(CreateRoleRequestDto dto);
        public Task<bool> UpdateRoleAsync(UpdateRoleRequestDto dto);
        public Task<bool> DeleteRoleAsync(int roleId);
        public Task<bool> RoleExistsAsync(int roleId);
        public Task<bool> RoleExistsAsync(string roleName);



    }
}
