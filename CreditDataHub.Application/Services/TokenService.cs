using CreditDataHub.Application.Interfaces;
using CreditDataHub.Domain.Entities;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace CreditDataHub.Application.Services
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _cfg;
        private readonly IMemoryCache _cache;

        public TokenService(IConfiguration cfg, IMemoryCache cache)
        {
            _cfg = cfg;
            _cache = cache;
        }

        public Task CacheTokenAsync(string email, string token, DateTime expiresAt)
        {
            var key = $"token:{email.ToLowerInvariant()}";
            var opts = new MemoryCacheEntryOptions
            {
                AbsoluteExpiration = new DateTimeOffset(expiresAt)
            };
            _cache.Set(key, token, opts);
            return Task.CompletedTask;
        }

        public Task<string?> GetCachedTokenAsync(string email)
        {
            var key = $"token:{email.ToLowerInvariant()}";
            _cache.TryGetValue<string>(key, out var token);
            return Task.FromResult(token);
        }

        public Task<(string Token, DateTime ExpiresAt)> GenerateTokenAsync(User user)
        {
            var jwt = _cfg.GetSection("Jwt");
            var key = jwt["Key"] ?? throw new InvalidOperationException("Jwt:Key missing");
            var issuer = jwt["Issuer"];
            var audience = jwt["Audience"];

            var now = DateTime.UtcNow;
            var expiresAt = now.Date.AddDays(1).AddTicks(-1); // end of current UTC day

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim("username", user.Username)
            };

            var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var creds = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

            var jwtToken = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                notBefore: now,
                expires: expiresAt,
                signingCredentials: creds
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(jwtToken);
            return Task.FromResult((tokenString, expiresAt));
        }
    }
}
