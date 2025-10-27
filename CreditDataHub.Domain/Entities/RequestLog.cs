using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreditDataHub.Domain.Entities
{
    public class RequestLog
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid RequestedByUserId { get; set; }
        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
        public string RequesterIp { get; set; } = default!;
        public string TargetType { get; set; } = default!; // "Person" or "Company"
        public Guid TargetId { get; set; }
    }
}
