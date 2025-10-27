using CreditDataHub.Application.Interfaces;
using CreditDataHub.Domain.Entities;
using CreditDataHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreditDataHub.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly CreditDataHubContext _db;
        public UserRepository(CreditDataHubContext db) => _db = db;

        public async Task AddAsync(User user) { await _db.Users.AddAsync(user); }

        public async Task<User?> GetByEmailAsync(string email) =>
            await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());

        public async Task<User?> GetByIdAsync(Guid id) =>
            await _db.Users.FirstOrDefaultAsync(u => u.Id == id);

        public async Task<User?> GetByUsernameAsync(string username) =>
            await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Username.ToLower() == username.ToLower());

        public async Task SaveChangesAsync() => await _db.SaveChangesAsync();

        public async Task UpdateAsync(User user)
        {
            _db.Users.Update(user);
            await Task.CompletedTask;
        }
    }
}
