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
    public class PersonRepository : IPersonRepository
    {
        private readonly CreditDataHubContext _db;
        public PersonRepository(CreditDataHubContext db) => _db = db;

        public async Task AddAsync(Person person) => await _db.Persons.AddAsync(person);

        public async Task<Person?> GetBySsnAsync(string ssn) =>
            await _db.Persons.Include(p => p.Requests).AsNoTracking().FirstOrDefaultAsync(p => p.SSN == ssn);

        public async Task SaveChangesAsync() => await _db.SaveChangesAsync();
    }
}
