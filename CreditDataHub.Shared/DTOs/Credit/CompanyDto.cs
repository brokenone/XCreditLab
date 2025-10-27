using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreditDataHub.Shared.DTOs.Credit
{
    public class CompanyDto
    {
        public Guid CompanyId { get; set; }
        public string Name { get; set; } = default!;
        public string Industry { get; set; } = default!;
        public Dictionary<string, decimal> Revenue { get; set; } = new();
        public int EmployeesCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<CreditRecordDto> CreditHistory { get; set; } = new();
    }
}
