using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SA.Api.Common;
using SA.Application.Assicurazioni;

namespace SA.Api.Controllers;

/// <summary>Compagnie e Gruppi assicurativi (vecchia OggettiAnagrafica/Assicurazioni.aspx).</summary>
[ApiController]
[Authorize]
[Route("api/assicurazioni")]
public sealed class AssicurazioniController(AssicurazioniService assicurazioni) : ControllerBase
{
    [HttpGet("tipi")]
    public Task<IReadOnlyList<TipoAssicurazioniDto>> Tipi(CancellationToken ct) => assicurazioni.TipiAsync(User.IdUtente(), User.IdCommittente(), ct);

    [HttpGet("{tipo}")]
    public async Task<ActionResult<ElencoAssicurazioni>> Elenco(string tipo, string? testo, int pagina = 1, int dimensione = 50, CancellationToken ct = default) =>
        this.ToHttp(await assicurazioni.CercaAsync(tipo, testo, pagina, dimensione, User.IdUtente(), User.IdCommittente(), ct));

    [HttpGet("{tipo}/{id:int}")]
    public async Task<ActionResult<SchedaAssicurazioneDto>> Scheda(string tipo, int id, CancellationToken ct) =>
        this.ToHttp(await assicurazioni.LeggiAsync(tipo, id, User.IdUtente(), User.IdCommittente(), ct));

    [HttpPut("{tipo}/{id:int}")]
    public async Task<ActionResult<int>> Aggiorna(string tipo, int id, [FromBody] DatiAssicurazione dati, CancellationToken ct) =>
        this.ToHttp(await assicurazioni.AggiornaAsync(tipo, id, dati, User.IdUtente(), User.IdCommittente(), ct));
}
