using SupportTicketAI.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketAI.Domain.Interfaces
{
    public interface ITicketRepository
    {
        Task<Ticket> GetTicketAsync(string ticketId);
        Task<IEnumerable<Ticket>> GetTicketsByUserAsync(string userId);
        Task AddTicketAsync(Ticket ticket);
        Task UpdateTicketAsync(Ticket ticket);
    }
}
