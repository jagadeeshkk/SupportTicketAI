using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketAI.Domain.Models
{
    public class AgentDecision
    {
        public string TicketId { get; set; }
        public string AgentName { get; set; }
        public bool Success { get; set; }
        public string Output { get; set; }
        public double Confidence { get; set; }
        public DateTime ExecutedAt { get; set; }
    }
}
