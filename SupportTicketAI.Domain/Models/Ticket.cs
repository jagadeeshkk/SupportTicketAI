using Newtonsoft.Json;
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
        [JsonProperty("id")]
        public string Id { get; set; }
        [JsonProperty("UserId")]
        public string UserId { get; set; }
        [JsonProperty("issueDescription")]
        public string IssueDescription { get; set; }
        [JsonProperty("status")]
        public TicketStatus Status { get; set; }        // <-- Shared enum
        [JsonProperty("priority")]
        public PriorityLevel Priority { get; set; }     // <-- Shared enum
        [JsonProperty("createdAt")]
        public DateTime CreatedAt { get; set; }
        [JsonProperty("resolvedAt")]
        public DateTime? ResolvedAt { get; set; }
        [JsonProperty("resolution")]
        public string Resolution { get; set; }
    }
}
