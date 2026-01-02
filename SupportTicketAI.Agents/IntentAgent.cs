using SupportTicketAI.Domain.Interfaces;
using SupportTicketAI.Domain.Models;
using SupportTicketAI.Infrastructure.OpenAI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketAI.Agents
{
    public class IntentAgent : IAgentService
    {
        private readonly OpenAIService _openAI;

        public IntentAgent(OpenAIService openAI)
        {
            _openAI = openAI;
        }

        public async Task<AgentDecision> ExecuteAsync(Ticket ticket)
        {
            var prompt = $"Classify the following support ticket into categories: Login, Payment, Deployment, Other.\n\nTicket: {ticket.IssueDescription}";
            var category = await _openAI.GetChatCompletionAsync(prompt);

            ticket.Priority = category.ToLower().Contains("critical") ? Shared.Enums.PriorityLevel.Critical : Shared.Enums.PriorityLevel.Medium;

            return new AgentDecision
            {
                TicketId = ticket.Id,
                AgentName = "IntentAgent",
                Success = !string.IsNullOrEmpty(category),
                Output = category,
                Confidence = 0.9,
                ExecutedAt = DateTime.UtcNow
            };
        }
    }
}
