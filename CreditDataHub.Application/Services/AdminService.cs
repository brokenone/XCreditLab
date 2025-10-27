using CreditDataHub.Application.Interfaces;
using CreditDataHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreditDataHub.Application.Services
{
    public class AdminService : IAdminService
    {
        private readonly IAdminRepository _adminRepository;

    public AdminService(IAdminRepository adminRepository)
    {
        _adminRepository = adminRepository;
    }

    public async Task<bool> RechargeBalanceAsync(string email, decimal amount)
    {
        var user = await _adminRepository.GetUserByEmailAsync(email);
        if (user == null)
            return false;

        user.Balance += amount;
        await _adminRepository.UpdateUserAsync(user);
        return true;
    }

    public async Task<IEnumerable<RequestLog>> GetRequestLogsAsync()
    {
        return await _adminRepository.GetRequestLogsAsync();
    }
}
}
