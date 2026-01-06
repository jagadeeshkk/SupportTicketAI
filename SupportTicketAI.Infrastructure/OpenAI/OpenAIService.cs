using Azure;
using Microsoft.Extensions.Configuration;
using OpenAI;
using OpenAI.Chat;
using SupportTicketAI.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketAI.Infrastructure.OpenAI
{
    public class OpenAIService: IOpenAIService
    {
        private readonly OpenAIClient _client;
        private readonly string _deploymentName;
        private readonly string _chatDeploymentName;

        public OpenAIService(IConfiguration config)
        {
            _client = new OpenAIClient(new AzureKeyCredential(Environment.GetEnvironmentVariable("OPENAI_API_KEY")));
            _deploymentName = "text-embedding-3-small";
            _chatDeploymentName= "gpt-4o-mini";
        }

        public async Task<string> GetChatCompletionAsync(string prompt)
        {
            // Get a ChatClient for the deployment name
            ChatClient chatClient = _client.GetChatClient(_chatDeploymentName);

            // Build the conversation
            var messages = new List<ChatMessage>();
            ChatMessage chatMessage= new SystemChatMessage("You are a helpful support AI assistant.");
            messages.Add(chatMessage);
            messages.Add(new UserChatMessage(prompt));

            // Call chat completions
            var response = await chatClient.CompleteChatAsync(messages);

            // Return the first assistant message
            return response.Value.Content[0].Text.ToString();
        }

        public async Task<float[]> GetEmbeddingAsync(string input)
        {
            var embeddingClient = _client.GetEmbeddingClient(_deploymentName);

            // Generate embeddings
            var response = await embeddingClient.GenerateEmbeddingsAsync(new List<string> { input });

            // Extract embedding vector correctly
            ReadOnlyMemory<float> vector = response.Value[0].ToFloats();

            return vector.ToArray();
            //var response = await _client.GetEmbeddingClient(_deploymentName).GenerateEmbeddingAsync(input);
            //var embeddingVector = response.Value.Embeddings[0].Embedding; // ✅ Embeddings collection
            //return embeddingVector.ToArray();
            //var response = await _client.GetEmbeddingsAsync(_deploymentName,new EmbeddingsOptions(input));
            //response.Value.Data[0].Embedding.ToArray();
            //return response.Value.Data[0].Embedding.ToArray();
        }
    }
}
