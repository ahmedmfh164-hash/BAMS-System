using BAMS.Application.DTOs.Requests.Auth;
using BAMS.Application.DTOs.Responses;
using System;
using System.Collections.Generic;
using System.Text;

namespace BAMS.Application.Interfaces.Servicies
{
    public interface IAuthService
    {
        public Task<TokenResponseDTO> LoginAsync(LoginRequestDTO login);
        public Task<TokenResponseDTO> RefreshAsync(RefreshRequestDTO request);
        public Task<TokenResponseDTO> LogoutAsync(LogoutRequestDTO request);

    }
}
