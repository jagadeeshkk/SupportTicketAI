using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketAI.Shared.Models
{
    public class TicketRequestDto
    {
        public string UserId { get; set; }
        public string IssueDescription { get; set; }
        public string Priority { get; set; }
    }
}
