using System;
using System.Collections.Generic;
using System.Text;

namespace BAMS.Application.DTOs.Requests.Auth
{
    public class LoginRequestDTO
    {
        public string? Email { get; set; }
        public string? Password { get; set; }

    }
}
