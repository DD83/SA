using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SA.Api.Auth;
using SA.Application.CentraleOperativa;

namespace SA.Api.Controllers;

[ApiController]
[Authorize(Policy = Policies.CentraleOperativa)]
[Route("api/centrale-operativa")]
public sealed class CentraleOperativaController(CentraleOperativaService centrale) : ControllerBase
{
    [HttpGet("pratiche")]
    public Task<IReadOnlyList<PraticaCentrale>> Pratiche([FromQuery] FiltriCentrale filtri, CancellationToken ct) =>
        centrale.CercaAsync(filtri, ct);
}
