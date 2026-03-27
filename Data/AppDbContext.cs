using DeveloperMemoryAI.Models;
using Microsoft.EntityFrameworkCore;
using static Azure.Core.HttpHeader;
namespace DeveloperMemoryAI.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

        public DbSet<Repository> Repositories { get; set; }
        public DbSet<Commit> Commits { get; set; }
        public DbSet<CommitEmbeddings> CommitEmbeddings { get; set; }
    }
}
