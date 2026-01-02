using SupportTicketAI.Domain.Interfaces;
using SupportTicketAI.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketAI.Agents
{
    public class EscalationAgent : IAgentService
    {
        private readonly ITicketRepository _repo;

        public EscalationAgent(ITicketRepository repo)
        {
            _repo = repo;
        }

        public async Task<AgentDecision> ExecuteAsync(Ticket ticket)
        {
            if (ticket.Resolution == null || ticket.Resolution.Length < 20)
            {
                ticket.Status = Shared.Enums.TicketStatus.Escalated;
                await _repo.UpdateTicketAsync(ticket);

                return new AgentDecision
                {
                    TicketId = ticket.Id,
                    AgentName = "EscalationAgent",
                    Success = true,
                    Output = "Ticket escalated to human support.",
                    Confidence = 1.0,
                    ExecutedAt = DateTime.UtcNow
                };
            }

            return new AgentDecision
            {
                TicketId = ticket.Id,
                AgentName = "EscalationAgent",
                Success = true,
                Output = "No escalation needed",
                Confidence = 1.0,
                ExecutedAt = DateTime.UtcNow
            };
        }
    }
}
