using GramSahayak.Application;
using Microsoft.AspNetCore.Mvc;

namespace GramSahayak.Api.Controllers;

[ApiController]
[Route("api/conversation")]
public sealed class ConversationController(IAIConversationService conversationService) : ControllerBase
{
    [HttpPost("message")]
    public async Task<ActionResult<ConversationResponseDto>> Message([FromBody] ConversationRequestDto request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Message)) return BadRequest("A message is required.");
        var response = await conversationService.RespondAsync(request, cancellationToken);
        return Ok(response);
    }
}
