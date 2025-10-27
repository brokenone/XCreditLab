using CreditDataHub.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreditDataHub.Infrastructure.Data
{
    public class DbInitializer
    {
        public static void Seed(CreditDataHubContext db)
        {
            if (db.Users.Any()) return;

            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = "admin",
                Email = "admin@example.com",
                Balance = 1000m,
                PasswordHash = new PasswordHasher<User>().HashPassword(null!, "Admin123!")
            };
            db.Users.Add(user);

            var person = new Person
            {
                PersonId = Guid.NewGuid(),
                SSN = "P-0001",
                Name = "John",
                SurName = "Doe",
                DateOfBirth = new DateTime(1990, 1, 1).ToUniversalTime(),
                Nationality = "US",
                Revenue = new Dictionary<string, decimal>
                {
                    { "2025-04", 5000m }, { "2025-05", 5200m }, { "2025-06", 5100m }, { "2025-07", 5300m }, { "2025-08", 5400m }, { "2025-09", 5500m }
                }
            };

            var credit = new CreditRecord
            {
                CreditId = Guid.NewGuid(),
                BankName = "Bank A",
                Description = "Personal Loan",
                PrincipalAmount = 10000m,
                InterestRate = 5.5,
                TotalAmount = 11000m,
                Currency = "USD",
                CreditHistoryRecord = new List<CreditHistoryRecord>
                {
                    new CreditHistoryRecord { Month = "2025-04", Amount = 500m, PaymentStatus = Shared.Enums.PaymentStatus.PaidOnTime },
                    new CreditHistoryRecord { Month = "2025-05", Amount = 500m, PaymentStatus = Shared.Enums.PaymentStatus.PaidOnTime }
                }
            };
            person.CreditHistory.Add(credit.CreditId, credit);

            db.Persons.Add(person);

            var company = new Company
            {
                CompanyId = Guid.NewGuid(),
                SSN = "C-0001",
                Name = "Acme Ltd",
                Industry = "Manufacturing",
                EmployeesCount = 42,
                CreatedAt = DateTime.UtcNow.AddYears(-5),
                Revenue = new Dictionary<string, decimal>
                {
                    { "2024-Q4", 250000m }, { "2025-Q1", 270000m }, { "2025-Q2", 300000m }, { "2025-Q3", 280000m }
                }
            };
            var ccredit = new CreditRecord
            {
                CreditId = Guid.NewGuid(),
                BankName = "Bank B",
                Description = "Business Line",
                PrincipalAmount = 50000m,
                InterestRate = 6.0,
                TotalAmount = 56000m,
                Currency = "USD",
                CreditHistoryRecord = new List<CreditHistoryRecord>
                {
                    new CreditHistoryRecord { Month = "2025-06", Amount = 2000m, PaymentStatus = Shared.Enums.PaymentStatus.PaidOnTime },
                    new CreditHistoryRecord { Month = "2025-07", Amount = 2000m, PaymentStatus = Shared.Enums.PaymentStatus.PaidLate }
                }
            };
            company.CreditHistory.Add(ccredit.CreditId, ccredit);

            db.Companies.Add(company);

            db.SaveChanges();
        }

        public static void MigrateDatabase(CreditDataHubContext context)
        {
            try
            {
                context.Database.Migrate();
                Console.WriteLine("Database migrated successfully.");

                Seed(context);
                Console.WriteLine("Database seeded successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Database migration failed: {ex.Message}");
            }
        }
    }
}
