using DeveloperMemoryAI.Models;

namespace DeveloperMemoryAI.Services.Git
{
    public class GitService : IGitService
    {
        private readonly HttpClient _httpClient;
        public GitService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("DevMemoryAI");
        }
        public async Task<List<Commit>> GetCommitsAsync(string owner, string repo)
        {
            var url = $"https://api.github.com/repos/{owner}/{repo}/commits";
            var response = await _httpClient.GetFromJsonAsync<List<dynamic>>(url);
            var commits = new List<Commit>();
            foreach (var item in response)
            {
                commits.Add(new Commit
                {
                    CommitHash = item.sha,
                    AuthorName = item.commit.author.name,
                    CommitMessage = item.commit.message,
                    CommitDate = item.commit.author.date
                });
            }

            return commits;
        }
    }
}
