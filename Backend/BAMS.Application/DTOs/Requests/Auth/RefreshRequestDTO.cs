using System;
using System.Collections.Generic;
using System.Text;

namespace BAMS.Application.DTOs.Requests.Auth
{
     public sealed record RefreshRequestDTO
    {
        public string RefreshToken {  get; set; }
        public string Email { get; set; }
    }
}
