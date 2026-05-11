using DevAssistAIDemo.Core.Abstractions;
using DevAssistAIDemo.Core.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace DevAssistAIDemo.API.Controllers;

[ApiController]
[Route("api/assistant")]
public sealed class AssistantController(IAssistantService assistantService) : ControllerBase
{
    [HttpPost("prompt")]
    public async Task<IActionResult> PromptAsync([FromBody] AssistantRequestContract request, CancellationToken cancellationToken)
    {
        var result = await assistantService.ExecuteAsync(request, cancellationToken);
        if (result.IsSuccess is false) return BadRequest(result.Error);
        return Ok(result.Reply);
    }
}
