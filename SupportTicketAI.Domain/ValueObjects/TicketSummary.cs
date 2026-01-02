using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketAI.Domain.ValueObjects
{
    public class TicketSummary
    {
        public string IssueDescription { get; }
        public string ShortSummary { get; }

        public TicketSummary(string issueDescription)
        {
            IssueDescription = issueDescription;
            ShortSummary = issueDescription.Length > 100
                ? issueDescription.Substring(0, 100) + "..."
                : issueDescription;
        }
    }
}
