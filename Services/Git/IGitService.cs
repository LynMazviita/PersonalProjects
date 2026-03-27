using DeveloperMemoryAI.Models;

namespace DeveloperMemoryAI.Services.Git
{
    public interface IGitService
    {
        Task<List<Commit>> GetCommitsAsync(string owner, string repo);
    }
}
