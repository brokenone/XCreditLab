using CreditDataHub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreditDataHub.Application.Interfaces
{
    public interface IAdminRepository
    {
        Task<User?> GetUserByEmailAsync(string email);
        Task UpdateUserAsync(User user);
        Task<IEnumerable<RequestLog>> GetRequestLogsAsync();
    }
}
