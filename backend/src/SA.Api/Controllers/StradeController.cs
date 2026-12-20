using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SA.Api.Common;
using SA.Application.Strade;

namespace SA.Api.Controllers;

/// <summary>Strade e Autostrade (vecchia OggettiAnagrafica/Strade.aspx).</summary>
[ApiController]
[Authorize]
[Route("api/strade")]
public sealed class StradeController(StradeService strade) : ControllerBase
{
    [HttpGet("tipi")]
    public Task<IReadOnlyList<TipoStradeDto>> Tipi(CancellationToken ct) => strade.TipiAsync(User.IdUtente(), User.IdCommittente(), ct);

    [HttpGet("{tipo}")]
    public async Task<ActionResult<ElencoStrade>> Elenco(string tipo, string? testo, int pagina = 1, int dimensione = 50, CancellationToken ct = default) =>
        this.ToHttp(await strade.CercaAsync(tipo, testo, pagina, dimensione, User.IdUtente(), User.IdCommittente(), ct));

    [HttpGet("{tipo}/{id:int}")]
    public async Task<ActionResult<SchedaStrada>> Scheda(string tipo, int id, CancellationToken ct) =>
        this.ToHttp(await strade.LeggiAsync(tipo, id, User.IdUtente(), User.IdCommittente(), ct));

    [HttpPut("{tipo}/{id:int}")]
    public async Task<ActionResult<int>> Aggiorna(string tipo, int id, [FromBody] DatiStrada dati, CancellationToken ct) =>
        this.ToHttp(await strade.AggiornaAsync(tipo, id, dati, User.IdUtente(), User.IdCommittente(), ct));
}
