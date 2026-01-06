using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Configuration;
using SupportTicketAI.Domain.Interfaces;
using SupportTicketAI.Domain.Models;
using SupportTicketAI.Shared.Enums;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Container = Microsoft.Azure.Cosmos.Container;

namespace SupportTicketAI.Infrastructure.Cosmos
{
    public class TicketRepository : ITicketRepository
    {
        private readonly Container _container;

        public TicketRepository(CosmosClient cosmosClient, IConfiguration configuration)
        {
            _container = cosmosClient.GetContainer("SupportTicketDB", "Tickets");
        }

        // Add new ticket
        public async Task AddTicketAsync(Ticket ticket)
        {
            ticket.Id ??= Guid.NewGuid().ToString();
            ticket.CreatedAt = DateTime.UtcNow;
            ticket.Status = TicketStatus.Created;

            await _container.CreateItemAsync(ticket, new PartitionKey(ticket.UserId));
        }

        // Get ticket by ID
        public async Task<Ticket> GetTicketAsync(string ticketId)
        {
            var query = new QueryDefinition("SELECT * FROM c WHERE c.id = @id")
                .WithParameter("@id", ticketId);

            var iterator = _container.GetItemQueryIterator<Ticket>(query);
            var results = await iterator.ReadNextAsync();

            return results.FirstOrDefault();
        }

        // Get all tickets for a user
        public async Task<IEnumerable<Ticket>> GetTicketsByUserAsync(string userId)
        {
            var query = new QueryDefinition("SELECT * FROM c");
            //var query = new QueryDefinition("SELECT * FROM c WHERE c.UserId = @userId")
            //    .WithParameter("@userId", userId);

            var iterator = _container.GetItemQueryIterator<Ticket>(query);
            var tickets = new List<Ticket>();

            while (iterator.HasMoreResults)
            {
                var response = await iterator.ReadNextAsync();
                tickets.AddRange(response);
            }

            return tickets;
        }

        // Update ticket (status/resolution)
        public async Task UpdateTicketAsync(Ticket ticket)
        {
            ticket.ResolvedAt ??= DateTime.UtcNow;

            await _container.UpsertItemAsync(ticket, new PartitionKey(ticket.UserId));
        }
    }
}
