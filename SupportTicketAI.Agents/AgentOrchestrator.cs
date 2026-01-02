using SupportTicketAI.Domain.Interfaces;
using SupportTicketAI.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketAI.Agents
{
    public class AgentOrchestrator
    {
        private readonly IEnumerable<IAgentService> _agents;

        public AgentOrchestrator(IEnumerable<IAgentService> agents)
        {
            _agents = agents;
        }

        public async Task<List<AgentDecision>> RunAsync(Ticket ticket)
        {
            var results = new List<AgentDecision>();

            foreach (var agent in _agents)
            {
                var result = await agent.ExecuteAsync(ticket);
                results.Add(result);
            }

            return results;
        }
    }
}
