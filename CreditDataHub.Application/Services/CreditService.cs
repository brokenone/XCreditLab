using CreditDataHub.Application.Interfaces;
using CreditDataHub.Domain.Entities;
using CreditDataHub.Shared.DTOs.Credit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreditDataHub.Application.Services
{
    public class CreditService : ICreditService
    {
        private readonly IPersonRepository _persons;
        private readonly ICompanyRepository _companies;
        private readonly IUserRepository _users;

        public CreditService(IPersonRepository persons, ICompanyRepository companies, IUserRepository users)
        {
            _persons = persons;
            _companies = companies;
            _users = users;
        }

        private const decimal RequestCost = 1m;

        public async Task<PersonDto?> GetPersonBySsnAsync(string ssn, Guid requestedByUserId, string requesterIp)
        {
            var person = await _persons.GetBySsnAsync(ssn);
            if (person == null) return null;

            var requester = await _users.GetByIdAsync(requestedByUserId);
            if (requester == null) throw new InvalidOperationException("Requesting user not found");

            if (requester.Balance < RequestCost) throw new InvalidOperationException("Insufficient balance");
            requester.Balance -= RequestCost;
            await _users.UpdateAsync(requester);
            await _users.SaveChangesAsync();

            // Log request
            person.Requests.Add(new RequestLog
            {
                Id = Guid.NewGuid(),
                RequestedByUserId = requestedByUserId,
                RequestedAt = DateTime.UtcNow,
                RequesterIp = requesterIp,
                TargetId = person.PersonId,
                TargetType = "Person"
            });
            await _persons.SaveChangesAsync();

            // Map to DTO (exclude requests/logs)
            var dto = new PersonDto
            {
                PersonId = person.PersonId,
                Name = person.Name,
                SurName = person.SurName,
                DateOfBirth = person.DateOfBirth,
                Nationality = person.Nationality,
                Revenue = person.Revenue.ToDictionary(k => k.Key, v => v.Value),
                CreditHistory = person.CreditHistory.Values.Select(cr => new CreditRecordDto
                {
                    CreditId = cr.CreditId,
                    BankName = cr.BankName,
                    Description = cr.Description,
                    PrincipalAmount = cr.PrincipalAmount,
                    InterestRate = cr.InterestRate,
                    TotalAmount = cr.TotalAmount,
                    Currency = cr.Currency,
                    CreditHistoryRecords = cr.CreditHistoryRecord.Select(h => new CreditHistoryRecordDto
                    {
                        Month = h.Month,
                        Amount = h.Amount,
                        PaymentStatus = h.PaymentStatus
                    }).ToList()
                }).ToList()
            };

            return dto;
        }

        public async Task<CompanyDto?> GetCompanyBySsnAsync(string ssn, Guid requestedByUserId, string requesterIp)
        {
            var company = await _companies.GetBySsnAsync(ssn);
            if (company == null) return null;

            var requester = await _users.GetByIdAsync(requestedByUserId);
            if (requester == null) throw new InvalidOperationException("Requesting user not found");

            if (requester.Balance < RequestCost) throw new InvalidOperationException("Insufficient balance");
            requester.Balance -= RequestCost;
            await _users.UpdateAsync(requester);
            await _users.SaveChangesAsync();

            // Log request
            company.Requests.Add(new RequestLog
            {
                Id = Guid.NewGuid(),
                RequestedByUserId = requestedByUserId,
                RequestedAt = DateTime.UtcNow,
                RequesterIp = requesterIp,
                TargetId = company.CompanyId,
                TargetType = "Company"
            });
            await _companies.SaveChangesAsync();

            var dto = new CompanyDto
            {
                CompanyId = company.CompanyId,
                Name = company.Name,
                Industry = company.Industry,
                CreatedAt = company.CreatedAt,
                EmployeesCount = company.EmployeesCount,
                Revenue = company.Revenue.ToDictionary(k => k.Key, v => v.Value),
                CreditHistory = company.CreditHistory.Values.Select(cr => new CreditRecordDto
                {
                    CreditId = cr.CreditId,
                    BankName = cr.BankName,
                    Description = cr.Description,
                    PrincipalAmount = cr.PrincipalAmount,
                    InterestRate = cr.InterestRate,
                    TotalAmount = cr.TotalAmount,
                    Currency = cr.Currency,
                    CreditHistoryRecords = cr.CreditHistoryRecord.Select(h => new CreditHistoryRecordDto
                    {
                        Month = h.Month,
                        Amount = h.Amount,
                        PaymentStatus = h.PaymentStatus
                    }).ToList()
                }).ToList()
            };

            return dto;
        }
    }
}
