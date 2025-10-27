using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Npgsql.EntityFrameworkCore.PostgreSQL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreditDataHub.Infrastructure.Data
{
    namespace CreditDataHub.Infrastructure.Data
    {
        public class CreditDataHubContextFactory : IDesignTimeDbContextFactory<CreditDataHubContext>
        {
            public CreditDataHubContext CreateDbContext(string[] args)
            {
                var optionsBuilder = new DbContextOptionsBuilder<CreditDataHubContext>();
                optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=CreditDataHub;Username=postgres;Password=p@ssw0rd");

                return new CreditDataHubContext(optionsBuilder.Options);
            }
        }
    }
}
