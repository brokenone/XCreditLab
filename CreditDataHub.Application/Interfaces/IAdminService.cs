using CreditDataHub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreditDataHub.Application.Interfaces
{
    public interface IAdminService
    {
        Task<bool> RechargeBalanceAsync(string email, decimal amount);
        Task<IEnumerable<RequestLog>> GetRequestLogsAsync();
    }
}
