using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreditDataHub.Domain.Entities
{
    public class Company
    {
        [Key]
        public Guid CompanyId { get; set; } = Guid.NewGuid();

        [Required]
        public string SSN { get; set; } = default!; // mapping key

        public string Name { get; set; } = default!;
        public string Industry { get; set; } = default!;

        [Column(TypeName = "jsonb")]
        public Dictionary<string, decimal> Revenue { get; set; } = new();

        public int EmployeesCount { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column(TypeName = "jsonb")]
        public Dictionary<Guid, CreditRecord> CreditHistory { get; set; } = new();

        public List<RequestLog> Requests { get; set; } = new();
    }
}
