using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketAI.Shared.AgentResultTypes
{
    public class AgentResult
    {
        public string AgentName { get; set; }
        public bool Success { get; set; }
        public string Output { get; set; }
        public double Confidence { get; set; }
    }
}
