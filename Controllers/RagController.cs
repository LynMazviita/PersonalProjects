using DeveloperMemoryAI.Services.RAG;
using Microsoft.AspNetCore.Mvc;

namespace DeveloperMemoryAI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RagController : ControllerBase
    {
        private readonly IRagService _rag;

        public RagController(IRagService rag)
        {
            _rag = rag;
        }
        [HttpGet("ask")]
        public async Task<IActionResult> Ask(string question)
        {
            var result = await _rag.Ask(question);
            return Ok(result);
        }

    }
}
