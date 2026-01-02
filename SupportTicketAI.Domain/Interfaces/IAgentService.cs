using SupportTicketAI.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketAI.Domain.Interfaces
{
    public interface IAgentService
    {
        Task<AgentDecision> ExecuteAsync(Ticket ticket);
    }
}
