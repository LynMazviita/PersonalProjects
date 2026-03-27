namespace DeveloperMemoryAI.Models
{
    public class CommitEmbeddings
    {
        public int EmbeddingID { get; set; }
        public int CommitID { get; set; }

        public string Embedding { get; set; } // JSON
        public DateTime CreatedDate { get; set; }

        public Commit Commit { get; set; }
    }
}
