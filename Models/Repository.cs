using static Azure.Core.HttpHeader;

namespace DeveloperMemoryAI.Models
{
    public class Repository
    {
        public int RepositoryID { get; set; }
        public string RepositoryName { get; set; }
        public string RepoUrl { get; set; }

        public List<Commit> Commits { get; set; }
    }
}
