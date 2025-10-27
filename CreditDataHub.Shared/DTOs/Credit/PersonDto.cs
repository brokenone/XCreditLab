using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreditDataHub.Shared.DTOs.Credit
{
    public class PersonDto
    {
        public Guid PersonId { get; set; }
        public string Name { get; set; } = default!;
        public string SurName { get; set; } = default!;
        public DateTime DateOfBirth { get; set; }
        public string Nationality { get; set; } = default!;
        public Dictionary<string, decimal> Revenue { get; set; } = new();
        public List<CreditRecordDto> CreditHistory { get; set; } = new();
    }
}
