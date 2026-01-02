using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketAI.Shared.Utils
{
    public static class PromptTemplates
    {
        public static string GenerateRAGPrompt(string userQuery, string context)
        {
            return $@"You are a support AI assistant.
Answer only using the provided context.

Context:
{context}

User Issue:
{userQuery}";
        }
    }
}
