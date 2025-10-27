using CreditDataHub.Shared.DTOs.Auth;
using CreditDataHub.Shared.DTOs.Credit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreditDataHub.Application.Interfaces
{
    public interface ICreditService
    {
        Task<PersonDto?> GetPersonBySsnAsync(string ssn, Guid requestedByUserId, string requesterIp);
        Task<CompanyDto?> GetCompanyBySsnAsync(string ssn, Guid requestedByUserId, string requesterIp);
    }
}
