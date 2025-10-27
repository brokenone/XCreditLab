using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CreditDataHub.Domain.Entities;

namespace CreditDataHub.Application.Interfaces
{
    public interface ICompanyRepository
    {
        Task<Company?> GetBySsnAsync(string ssn);
        Task AddAsync(Company company);
        Task SaveChangesAsync();
    }
}
