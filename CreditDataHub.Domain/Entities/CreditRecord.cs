using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreditDataHub.Domain.Entities
{
    public class CreditRecord
    {
        public Guid CreditId { get; set; } = Guid.NewGuid();
        public string BankName { get; set; } = default!;
        public string Description { get; set; } = default!;
        public decimal PrincipalAmount { get; set; }
        public double InterestRate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Currency { get; set; } = "USD";
        public List<CreditHistoryRecord> CreditHistoryRecord { get; set; } = new();
    }
}
