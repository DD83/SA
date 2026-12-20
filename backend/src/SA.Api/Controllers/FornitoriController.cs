using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SA.Api.Common;
using SA.Application.Fornitori;

namespace SA.Api.Controllers;

/// <summary>Anagrafiche dei fornitori (vecchia OggettiAnagrafica/Fornitori.aspx): CLO, Enti, Periti, ...</summary>
[ApiController]
[Authorize]
[Route("api/fornitori")]
public sealed class FornitoriController(FornitoriService fornitori, VeicoliFornitoriService veicoli) : ControllerBase
{
    [HttpGet("modelli-veicoli")]
    public Task<IReadOnlyList<ModelloVeicolo>> Modelli(CancellationToken ct) => veicoli.ModelliAsync(ct);

    [HttpPost("{tipo}/{id:int}/veicoli")]
    public async Task<ActionResult<int>> NuovoVeicolo(string tipo, int id, [FromBody] DatiVeicolo dati, CancellationToken ct) =>
        this.ToHttp(await veicoli.SalvaAsync(tipo, id, null, dati, User.IdUtente(), User.IdCommittente(), ct));

    [HttpPut("{tipo}/{id:int}/veicoli/{idVeicolo:int}")]
    public async Task<ActionResult<int>> AggiornaVeicolo(string tipo, int id, int idVeicolo, [FromBody] DatiVeicolo dati, CancellationToken ct) =>
        this.ToHttp(await veicoli.SalvaAsync(tipo, id, idVeicolo, dati, User.IdUtente(), User.IdCommittente(), ct));

    [HttpDelete("{tipo}/{id:int}/veicoli/{idVeicolo:int}")]
    public async Task<ActionResult<int>> EliminaVeicolo(string tipo, int id, int idVeicolo, CancellationToken ct) =>
        this.ToHttp(await veicoli.EliminaAsync(tipo, id, idVeicolo, User.IdUtente(), User.IdCommittente(), ct));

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
