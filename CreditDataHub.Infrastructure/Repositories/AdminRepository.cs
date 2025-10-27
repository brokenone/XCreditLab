using CreditDataHub.Application.Interfaces;
using CreditDataHub.Domain.Entities;
using CreditDataHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreditDataHub.Infrastructure.Repositories
{
    public class AdminRepository : IAdminRepository
    {
        private readonly CreditDataHubContext _context;

        public AdminRepository(CreditDataHubContext context)
        {
            _context = context;
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task UpdateUserAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<RequestLog>> GetRequestLogsAsync()
        {
            return await _context.RequestLogs.AsNoTracking().ToListAsync();
        }
    }
}
