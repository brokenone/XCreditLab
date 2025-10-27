using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CreditDataHub.Domain.Entities;

namespace CreditDataHub.Application.Interfaces
{
    public interface ITokenService
    {
        Task<(string Token, DateTime ExpiresAt)> GenerateTokenAsync(User user);
        Task CacheTokenAsync(string email, string token, DateTime expiresAt);
        Task<string?> GetCachedTokenAsync(string email);
    }
}
