using SupportTicketAI.Domain.Interfaces;
using SupportTicketAI.Domain.Models;
using SupportTicketAI.Infrastructure.OpenAI;
using SupportTicketAI.Shared.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketAI.Agents
{
    public class ReasoningAgent : IAgentService
    {
        private readonly OpenAIService _openAI;

        public ReasoningAgent(OpenAIService openAI)
        {
            _openAI = openAI;
            
        }

        public async Task<AgentDecision> ExecuteAsync(Ticket ticket)
        {
            var prompt = PromptTemplates.GenerateRAGPrompt(ticket.IssueDescription, ticket.Resolution ?? "");
            var aiResponse = await _openAI.GetChatCompletionAsync(prompt);

            return new AgentDecision
            {
                TicketId = ticket.Id,
                AgentName = "ReasoningAgent",
                Success = !string.IsNullOrEmpty(aiResponse),
                Output = aiResponse,
                Confidence = 0.9,
                ExecutedAt = DateTime.UtcNow
            };
        }
    }
}
