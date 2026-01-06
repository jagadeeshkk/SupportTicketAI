using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketAI.Infrastructure.Qdrant
{
    public class QdrantService
    {
        private readonly HttpClient _http;
        private readonly string _collectionName;

        public QdrantService(HttpClient http)
        {
            _http = http;
            _collectionName = "tickets";
        }

        #region Store Vector

        public async Task<bool> UpsertVectorAsync(string ticketId, float[] embedding, string content)
        {
            var payload = new
            {
                points = new[]
                {
                    new {
                        id = ticketId,
                        vector = embedding,
                        payload = new { content }
                    }
                }
            };

            var response = await _http.PutAsJsonAsync(
                $"collections/{_collectionName}/points?wait=true", payload);
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Qdrant Error: {error}");
                throw new Exception($"Failed to upsert vector: {error}");
            }
            return response.IsSuccessStatusCode;
        }

        #endregion

        #region Search Vectors

        public async Task<List<QdrantSearchResult>> SearchAsync(float[] embedding, int topK = 5)
        {
            var payload = new
            {
                vector = embedding,
                top = topK
            };

            var response = await _http.PostAsJsonAsync(
                $"collections/{_collectionName}/points/search", payload);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<QdrantSearchResponse>();

            // Map to simplified result
            return result?.Result?.Select(r => new QdrantSearchResult
            {
                TicketId = r.Id.ToString(),
                Content = r.Payload?.content?.ToString(),
                Score = r.Score
            }).ToList() ?? new List<QdrantSearchResult>();
        }

        #endregion
    }

    #region Qdrant Response Models

    public class QdrantSearchResponse
    {
        public List<QdrantPointResult> Result { get; set; }
    }

    public class QdrantPointResult
    {
        public object Id { get; set; }
        public float Score { get; set; }
        public dynamic Payload { get; set; }
    }

    public class QdrantSearchResult
    {
        public string TicketId { get; set; }
        public string Content { get; set; }
        public float Score { get; set; }
    }
    #endregion
}
