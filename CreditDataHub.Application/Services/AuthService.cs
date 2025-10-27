using CreditDataHub.Application.Interfaces;
using CreditDataHub.Domain.Entities;
using CreditDataHub.Shared.DTOs.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreditDataHub.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _users;
        private readonly ITokenService _tokens;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly ILogger<AuthService> _logger;

        public AuthService(IUserRepository users, ITokenService tokens, ILogger<AuthService> logger)
        {
            _users = users;
            _tokens = tokens;
            _passwordHasher = new PasswordHasher<User>();
            _logger = logger;
        }

        public async Task<(bool Success, AuthResponseDto? Response, string? Error)> RegisterAsync(RegisterRequestDto request)
        {
            var byEmail = await _users.GetByEmailAsync(request.Email);
            if (byEmail != null) return (false, null, "Email already in use");

            var byUser = await _users.GetByUsernameAsync(request.Username);
            if (byUser != null) return (false, null, "Username already in use");

            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = request.Username,
                Email = request.Email,
                Balance = 1000m,
                CreatedAt = DateTime.UtcNow
            };
            user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

            await _users.AddAsync(user);
            await _users.SaveChangesAsync();

            var (token, expiresAt) = await _tokens.GenerateTokenAsync(user);
            await _tokens.CacheTokenAsync(user.Email, token, expiresAt);

            var response = new AuthResponseDto { Token = token, ExpiresAt = expiresAt, Balance = user.Balance };
            return (true, response, null);
        }

        public async Task<(bool Success, AuthResponseDto? Response, string? Error)> LoginAsync(LoginRequestDto request)
        {
            User? user = null;
            if (request.EmailOrUsername.Contains("@"))
                user = await _users.GetByEmailAsync(request.EmailOrUsername);
            else
                user = await _users.GetByUsernameAsync(request.EmailOrUsername);

            if (user == null) return (false, null, "Invalid credentials");

            var verify = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
            if (verify != PasswordVerificationResult.Success) return (false, null, "Invalid credentials");

            var (token, expiresAt) = await _tokens.GenerateTokenAsync(user);
            await _tokens.CacheTokenAsync(user.Email, token, expiresAt);

            var response = new AuthResponseDto { Token = token, ExpiresAt = expiresAt, Balance = user.Balance };
            return (true, response, null);
        }
    }
}
