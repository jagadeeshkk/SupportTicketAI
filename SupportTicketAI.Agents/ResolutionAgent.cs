using SupportTicketAI.Domain.Interfaces;
using SupportTicketAI.Domain.Models;
using SupportTicketAI.Infrastructure.OpenAI;
using SupportTicketAI.Infrastructure.Qdrant;
using SupportTicketAI.Shared.Utils;

namespace SupportTicketAI.Agents
{
    public class ResolutionAgent : IAgentService
    {
        private readonly OpenAIService _openAI;

        public ResolutionAgent(OpenAIService openAI)
        {
            _openAI = openAI;
        }
        public async Task<AgentDecision> ExecuteAsync(Ticket ticket)
        {
            var prompt = PromptTemplates.GenerateRAGPrompt(ticket.IssueDescription, ticket.Resolution);

            var aiResponse = await _openAI.GetChatCompletionAsync(prompt);

            return new AgentDecision
            {
                TicketId = ticket.Id,
                AgentName = "ResolutionAgent",
                Success = !string.IsNullOrEmpty(aiResponse),
                Output = aiResponse,
                Confidence = 0.9, // Example: you can compute confidence dynamically
                ExecutedAt = DateTime.UtcNow
            };
        }
    }
}
