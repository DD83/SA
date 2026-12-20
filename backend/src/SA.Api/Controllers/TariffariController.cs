using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SA.Api.Common;
using SA.Application.Tariffari;

namespace SA.Api.Controllers;

/// <summary>Tariffario (vecchia OggettiAnagrafica/Tariffari.aspx).</summary>
[ApiController]
[Authorize]
[Route("api/tariffari")]
public sealed class TariffariController(TariffariService tariffari) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ElencoTariffe>> Elenco(int? tipo, CancellationToken ct) =>
        this.ToHttp(await tariffari.ElencoAsync(tipo, User.IdUtente(), User.IdCommittente(), ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RigaTariffa>> Leggi(int id, CancellationToken ct) =>
        this.ToHttp(await tariffari.LeggiAsync(id, User.IdUtente(), User.IdCommittente(), ct));

    [HttpPut("{id:int}")]
    public async Task<ActionResult<int>> Aggiorna(int id, [FromBody] DatiTariffa dati, CancellationToken ct) =>
        this.ToHttp(await tariffari.AggiornaAsync(id, dati, User.IdUtente(), User.IdCommittente(), ct));
}
