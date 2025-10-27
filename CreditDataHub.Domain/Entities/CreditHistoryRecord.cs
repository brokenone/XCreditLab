using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CreditDataHub.Shared.Enums;

namespace CreditDataHub.Domain.Entities
{
    public class CreditHistoryRecord
    {
        public string Month { get; set; } = default!; // "MM/yyyy" or "2025-09"
        public decimal Amount { get; set; }
        public PaymentStatus PaymentStatus { get; set; }
    }
}
