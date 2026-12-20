using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SA.Api.Auth;
using SA.Application.InterventiAperti;

namespace SA.Api.Controllers;

/// <summary>Vecchia pagina Ricerche/COInterventiAperti.aspx (menu Sala Operativa › Interventi aperti).</summary>
[ApiController]
[Authorize(Policy = Policies.InterventiAperti)]
[Route("api/interventi-aperti")]
public sealed class InterventiApertiController(InterventiApertiService service) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<InterventoAperto>> Get(CancellationToken ct) => service.ApertiAsync(ct);
}
