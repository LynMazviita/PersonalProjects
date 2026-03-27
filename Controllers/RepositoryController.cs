using DeveloperMemoryAI.Data;
using DeveloperMemoryAI.Models;
using DeveloperMemoryAI.Services.AI;
using DeveloperMemoryAI.Services.Git;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace DeveloperMemoryAI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RepositoryController : ControllerBase
    {
        private readonly IGitService _gitService;
        private readonly AppDbContext _context;
        private readonly IOllamaService _ollama;

        public RepositoryController(IGitService gitService, AppDbContext context, IOllamaService ollama)
        {
            _gitService = gitService;
            _context = context;
            _ollama = ollama;
        }

        [HttpPost("index")]
        public async Task<IActionResult> Index(string owner, string repo)
        {
            var repository = new Repository { RepositoryName = repo };
            _context.Repositories.Add(repository);
            await _context.SaveChangesAsync();

            var commits = await _gitService.GetCommitsAsync(owner, repo);

            foreach (var commit in commits)
            {
                commit.RepositoryID = repository.RepositoryID;
                _context.Commits.Add(commit);
                await _context.SaveChangesAsync();

                var embedding = await _ollama.GetEmbedding(commit.CommitMessage);

                _context.CommitEmbeddings.Add(new CommitEmbeddings
                {
                    CommitID = commit.CommitID,
                    Embedding = JsonSerializer.Serialize(embedding)
                });

                await _context.SaveChangesAsync();
            }

            return Ok("Indexed successfully");
        }
    }
}
