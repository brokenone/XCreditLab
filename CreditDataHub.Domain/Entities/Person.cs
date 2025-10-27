using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreditDataHub.Domain.Entities
{
    public class Person
    {
        [Key]
        public Guid PersonId { get; set; } = Guid.NewGuid();

        [Required]
        public string SSN { get; set; } = default!; // mapping key

        public string Name { get; set; } = default!;
        public string SurName { get; set; } = default!;
        public DateTime DateOfBirth { get; set; }
        public string Nationality { get; set; } = default!;

        // Stored as jsonb in postgres
        [Column(TypeName = "jsonb")]
        public Dictionary<string, decimal> Revenue { get; set; } = new();

        // CreditHistory stored as jsonb mapping creditId -> CreditRecord
        [Column(TypeName = "jsonb")]
        public Dictionary<Guid, CreditRecord> CreditHistory { get; set; } = new();

        public List<RequestLog> Requests { get; set; } = new();
    }
}
