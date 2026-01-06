using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketAI.Domain.Interfaces
{
    public interface IOpenAIService
    {
        Task<string> GetChatCompletionAsync(string prompt);
        Task<float[]> GetEmbeddingAsync(string input);
    }
}
