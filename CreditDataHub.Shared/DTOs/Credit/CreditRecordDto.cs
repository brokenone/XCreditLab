using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreditDataHub.Shared.DTOs.Credit
{
    public class CreditRecordDto
    {
        public Guid CreditId { get; set; }
        public string BankName { get; set; } = default!;
        public string Description { get; set; } = default!;
        public decimal PrincipalAmount { get; set; }
        public double InterestRate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Currency { get; set; } = default!;
        public List<CreditHistoryRecordDto> CreditHistoryRecords { get; set; } = new();
    }
}
