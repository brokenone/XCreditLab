using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using CreditDataHub.Domain.Entities;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace CreditDataHub.Infrastructure.Data
{
    public class CreditDataHubContext : DbContext
    {
        public CreditDataHubContext(DbContextOptions<CreditDataHubContext> opts) : base(opts) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Person> Persons { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<RequestLog> RequestLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
            modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();

            modelBuilder.Entity<Person>().HasIndex(p => p.SSN).IsUnique();
            modelBuilder.Entity<Company>().HasIndex(c => c.SSN).IsUnique();

            var dateTimeConverter = new ValueConverter<DateTime, DateTime>(
                v => v.Kind == DateTimeKind.Utc ? v : v.ToUniversalTime(),
                v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

            // jsonb 
            base.OnModelCreating(modelBuilder);
        }
    }
}
