using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CreditDataHub.Shared.DTOs.Auth;

namespace CreditDataHub.Application.Interfaces
{
    public interface IAuthService
    {
        Task<(bool Success, AuthResponseDto? Response, string? Error)> RegisterAsync(RegisterRequestDto request);
        Task<(bool Success, AuthResponseDto? Response, string? Error)> LoginAsync(LoginRequestDto request);
    }
}
