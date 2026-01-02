using SupportTicketAI.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketAI.Domain.Models
{
    public class Ticket
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public string IssueDescription { get; set; }
        public TicketStatus Status { get; set; }        // <-- Shared enum
        public PriorityLevel Priority { get; set; }     // <-- Shared enum
        public DateTime CreatedAt { get; set; }
        public DateTime? ResolvedAt { get; set; }
        public string Resolution { get; set; }
    }
}
