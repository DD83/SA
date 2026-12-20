using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SA.Api.Common;
using SA.Application.Utenti;

namespace SA.Api.Controllers;

/// <summary>Utenti del committente e loro ruoli (vecchia OggettiAnagrafica/Utenti.aspx).</summary>
[ApiController]
[Authorize]
[Route("api/utenti")]
public sealed class UtentiController(UtentiService utenti) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ElencoUtentiDto>> Elenco([FromQuery] FiltriUtenti filtri, CancellationToken ct) =>
        this.ToHttp(await utenti.CercaAsync(filtri, User.IdUtente(), User.IdCommittente(), ct));

    [HttpPost]
    public async Task<ActionResult<PasswordGenerata>> Nuovo([FromBody] NuovoUtente dati, CancellationToken ct) =>
        this.ToHttp(await utenti.NuovoAsync(dati, User.IdUtente(), User.IdCommittente(), ct));

    [HttpPost("{id:int}/password")]
    public async Task<ActionResult<PasswordGenerata>> ReimpostaPassword(int id, CancellationToken ct) =>
        this.ToHttp(await utenti.ReimpostaPasswordAsync(id, User.IdUtente(), User.IdCommittente(), ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<SchedaUtenteDto>> Scheda(int id, CancellationToken ct) =>
        this.ToHttp(await utenti.LeggiAsync(id, User.IdUtente(), User.IdCommittente(), ct));

    [HttpPut("{id:int}")]
    public async Task<ActionResult<int>> Aggiorna(int id, [FromBody] DatiUtente dati, CancellationToken ct) =>
        this.ToHttp(await utenti.AggiornaAsync(id, dati, User.IdUtente(), User.IdCommittente(), ct));
}
