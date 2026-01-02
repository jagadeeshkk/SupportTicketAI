using SupportTicketAI.Domain.Interfaces;
using SupportTicketAI.Domain.Models;
using SupportTicketAI.Infrastructure.OpenAI;
using SupportTicketAI.Infrastructure.Qdrant;
using System.Net.Sockets;

namespace SupportTicketAI.Agents
{
    public class RetrievalAgent : IAgentService
    {
        private readonly OpenAIService _openAI;
        private readonly QdrantService _qdrant;

        public RetrievalAgent(OpenAIService openAI, QdrantService qdrant)
        {
            _openAI = openAI;
            _qdrant = qdrant;
        }

        public async Task<AgentDecision> ExecuteAsync(Ticket ticket)
        {
            // 1️⃣ Get embedding for ticket description
            var vector = await _openAI.GetEmbeddingAsync(ticket.IssueDescription);

            // 2️⃣ Search Qdrant for top 5 similar tickets/articles
            var topResults = await _qdrant.SearchAsync(vector, topK: 5);

            // 3️⃣ Build output summary for reasoning
            var output = string.Join("\n", topResults.Select(r => r.Content));

            return new AgentDecision
            {
                TicketId = ticket.Id,
                AgentName = "RetrievalAgent",
                Success = topResults.Any(),
                Output = output,
                Confidence = 1.0,
                ExecutedAt = DateTime.UtcNow
            };
        }
    }
}
