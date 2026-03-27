namespace DeveloperMemoryAI.Services.AI
{
    public interface IOllamaService
    {
        Task<List<float>> GetEmbedding(string text); //ask about the float
        Task<string> GenerateResponse(string prompt);
    }
}
