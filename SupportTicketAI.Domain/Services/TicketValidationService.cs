using SupportTicketAI.Domain.Models;
using SupportTicketAI.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketAI.Domain.Services
{
    public class TicketValidationService
    {
        public bool IsValidPriority(PriorityLevel priority) =>
            Enum.IsDefined(typeof(PriorityLevel), priority);

        public bool CanResolve(Ticket ticket, double confidenceScore) =>
            ticket.Status == TicketStatus.InProgress && confidenceScore >= 0.8;
    }
}
