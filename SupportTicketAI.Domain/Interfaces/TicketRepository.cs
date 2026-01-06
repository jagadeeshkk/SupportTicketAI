using Microsoft.Azure.Cosmos;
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

namespace SupportTicketAI.Domain.Interfaces
{
    public class TicketRepository : ITicketRepository
    {
        private readonly Container _container;

        public TicketRepository(CosmosClient client, string databaseName, string containerName)
        {
            _container = client.GetContainer(databaseName, containerName);
        }

        public async Task AddTicketAsync(Ticket ticket)
        {
            ticket.Id ??= Guid.NewGuid().ToString();
            ticket.CreatedAt = DateTime.UtcNow;
            ticket.Status = TicketStatus.Created;

            await _container.CreateItemAsync(ticket, new PartitionKey(ticket.UserId));
        }

        public async Task<Ticket> GetTicketAsync(string ticketId)
        {
            var query = new QueryDefinition("SELECT * FROM c WHERE c.id = @id")
                .WithParameter("@id", ticketId);

            var iterator = _container.GetItemQueryIterator<Ticket>(query);
            var tickets = await iterator.ReadNextAsync();

            return tickets.FirstOrDefault();
        }

        public async Task<IEnumerable<Ticket>> GetTicketsByUserAsync(string userId)
        {
            var query = new QueryDefinition("SELECT * FROM c");
            //var query = new QueryDefinition("SELECT * FROM c WHERE c.UserId = @userId")
            //    .WithParameter("@userId", userId);

            var iterator = _container.GetItemQueryIterator<Ticket>(query);
            var tickets = new List<Ticket>();

            while (iterator.HasMoreResults)
            {
                tickets.AddRange(await iterator.ReadNextAsync());
            }

            return tickets;
        }

        public async Task UpdateTicketAsync(Ticket ticket)
        {
            ticket.ResolvedAt ??= DateTime.UtcNow;

            await _container.UpsertItemAsync(ticket, new PartitionKey(ticket.UserId));
        }
    }
}
