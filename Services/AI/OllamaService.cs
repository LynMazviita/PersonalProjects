using System.Text.Json;

namespace DeveloperMemoryAI.Services.AI
{
    public class OllamaService : IOllamaService
    {
        private readonly HttpClient _httpClient;

        public OllamaService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        Task<string> IOllamaService.GenerateResponse(string prompt)
        {
            throw new NotImplementedException();
        }

        public async Task<List<float>> GetEmbedding(string text)
        {
            var request = new
            {
                model = "nomic-embed-text",
                prompt = text
            };
            var response = await _httpClient.PostAsJsonAsync("http://localhost:11434/api/embeddings", request);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadFromJsonAsync<JsonElement>();
            var embeddingArray = result.GetProperty("embedding");
            var embedding = new List<float>();

            foreach (var item in embeddingArray.EnumerateArray())
            {
                embedding.Add(item.GetSingle());
            }
            return embedding;

        }

        public async Task<string> GenerateResponse(string prompt)
        {
            var request = new
            {
                model = "llama3",
                prompt = prompt,
                stream = false
            };
            var response = await _httpClient.PostAsJsonAsync("http://localhost:11434/api/generate", request);
            var result = await response.Content.ReadFromJsonAsync<dynamic>();

            return result.response;
        }
    }
}
