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
    public class CompanyRepository : ICompanyRepository
    {
        private readonly CreditDataHubContext _db;
        public CompanyRepository(CreditDataHubContext db) => _db = db;

        public async Task AddAsync(Company company) => await _db.Companies.AddAsync(company);

        public async Task<Company?> GetBySsnAsync(string ssn) =>
            await _db.Companies.Include(c => c.Requests).AsNoTracking().FirstOrDefaultAsync(c => c.SSN == ssn);

        public async Task SaveChangesAsync() => await _db.SaveChangesAsync();
    }
}
