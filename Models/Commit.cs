namespace DeveloperMemoryAI.Models
{
    public class Commit
    {
        public int CommitID { get; set; }
        public int RepositoryID { get; set; }

        public string CommitHash { get; set; }
        public string AuthorName { get; set; }
        public string CommitMessage { get; set; }
        public DateTime CommitDate { get; set; }

        public Repository Repository { get; set; }
    }
}
