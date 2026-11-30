using GramSahayak.Application;
using Microsoft.AspNetCore.Mvc;

namespace GramSahayak.Api.Controllers;

[ApiController]
[Route("api/schemes")]
public sealed class SchemesController(ISchemeService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        => Ok(await service.GetSchemesAsync(cancellationToken));

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id, CancellationToken cancellationToken)
    {
        var scheme = await service.GetSchemeAsync(id, cancellationToken);
        return scheme is null ? NotFound() : Ok(scheme);
    }
}
