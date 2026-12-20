using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SA.Api.Common;
using SA.Application.Soggetti;

namespace SA.Api.Controllers;

/// <summary>
/// Anagrafica, indirizzo e contatti del soggetto dietro un fornitore, una compagnia o un utente.
/// contesto = fornitori | assicurazioni | utenti; tipo = tipo dell'elenco (per gli utenti "-").
/// </summary>
[ApiController]
[Authorize]
[Route("api/soggetti")]
public sealed class SoggettiController(SoggettiService soggetti) : ControllerBase
{
    [HttpGet("{contesto}/{tipo}/{id:int}")]
    public async Task<ActionResult<SoggettoDto>> Leggi(string contesto, string tipo, int id, CancellationToken ct) =>
        this.ToHttp(await soggetti.LeggiAsync(contesto, tipo, id, User.IdUtente(), User.IdCommittente(), ct));

    [HttpPut("{contesto}/{tipo}/{id:int}")]
    public async Task<ActionResult<int>> Salva(string contesto, string tipo, int id, [FromBody] Soggetto dati, CancellationToken ct) =>
        this.ToHttp(await soggetti.SalvaAsync(contesto, tipo, id, dati, User.IdUtente(), User.IdCommittente(), ct));

    [HttpGet("tipi-contatto")]
    public Task<IReadOnlyList<TipoContatto>> TipiContatto(CancellationToken ct) => soggetti.TipiContattoAsync(ct);

    [HttpGet("comuni")]
    public Task<IReadOnlyList<ComuneDto>> Comuni(string? testo, CancellationToken ct) => soggetti.CercaComuniAsync(testo, ct);
}
