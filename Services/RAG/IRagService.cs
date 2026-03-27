namespace DeveloperMemoryAI.Services.RAG
{
    public interface IRagService
    {
        Task<string>Ask(string question);
    }
}
