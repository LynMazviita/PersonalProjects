using DeveloperMemoryAI.Data;
using DeveloperMemoryAI.Services.AI;
using System.Text.Json;

namespace DeveloperMemoryAI.Services.RAG
{
    public class RagService: IRagService
    {
        private readonly AppDbContext _context;
        private readonly IOllamaService _ollama;
        public RagService(AppDbContext context, IOllamaService ollama) {
            _context = context;
            _ollama = ollama;
        }
        public async Task<string> Ask(string question)
        {
            var queryEmbedding = await _ollama.GetEmbedding(question);

            var commits = _context.Commits.ToList();

            var scored = commits.Select(c =>
            {
                var emb = JsonSerializer.Deserialize<List<float>>(
                    _context.CommitEmbeddings.First(e => e.CommitID == c.CommitID).Embedding
                );

                double score = CosineSimilarity(queryEmbedding, emb);

                return new { Commit = c, Score = score };
            });

            var top = scored.OrderByDescending(x => x.Score).Take(5);

            var contextText = string.Join("\n", top.Select(x => x.Commit.CommitMessage));

            var prompt = $"Context:\n{contextText}\n\nQuestion:\n{question}";

            return await _ollama.GenerateResponse(prompt);
        }

        private double CosineSimilarity(List<float> v1, List<float> v2)
        {
            double dot = 0, mag1 = 0, mag2 = 0;

            for (int i = 0; i < v1.Count; i++)
            {
                dot += v1[i] * v2[i];
                mag1 += Math.Pow(v1[i], 2);
                mag2 += Math.Pow(v2[i], 2);
            }

            return dot / (Math.Sqrt(mag1) * Math.Sqrt(mag2));
        }
    }
}
