using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SA.Api.Common;
using SA.Application.Fornitori;

namespace SA.Api.Controllers;

/// <summary>Anagrafiche dei fornitori (vecchia OggettiAnagrafica/Fornitori.aspx): CLO, Enti, Periti, ...</summary>
[ApiController]
[Authorize]
[Route("api/fornitori")]
public sealed class FornitoriController(FornitoriService fornitori) : ControllerBase
{
    [HttpGet("tipi")]
    public Task<IReadOnlyList<TipoFornitoreDto>> Tipi(CancellationToken ct) =>
        fornitori.TipiAsync(User.IdUtente(), User.IdCommittente(), ct);

    [HttpGet("{tipo}")]
    public async Task<ActionResult<ElencoFornitori>> Elenco(string tipo, [FromQuery] FiltriFornitori filtri, CancellationToken ct) =>
        this.ToHttp(await fornitori.CercaAsync(tipo, filtri, User.IdUtente(), User.IdCommittente(), ct));

    [HttpGet("{tipo}/{id:int}")]
    public async Task<ActionResult<SchedaFornitore>> Scheda(string tipo, int id, CancellationToken ct) =>
        this.ToHttp(await fornitori.LeggiAsync(tipo, id, User.IdUtente(), User.IdCommittente(), ct));

    [HttpPut("{tipo}/{id:int}")]
    public async Task<ActionResult<int>> Aggiorna(string tipo, int id, [FromBody] DatiModificabiliFornitore dati, CancellationToken ct) =>
        this.ToHttp(await fornitori.AggiornaAsync(tipo, id, dati, User.IdUtente(), User.IdCommittente(), ct));
}
