using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SA.Api.Common;
using SA.Application.Anagrafiche;

namespace SA.Api.Controllers;

/// <summary>Anagrafiche (vecchie pagine OggettiAnagrafica/*.aspx). I permessi li controlla il servizio, per funzione.</summary>
[ApiController]
[Authorize]
[Route("api/anagrafiche")]
public sealed class AnagraficheController(AnagraficheService anagrafiche) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<AnagraficaDto>> Disponibili(CancellationToken ct) =>
        anagrafiche.DisponibiliAsync(User.IdUtente(), User.IdCommittente(), ct);

    [HttpGet("{codice}")]
    public async Task<ActionResult<AnagraficaDto>> Definizione(string codice, CancellationToken ct) =>
        this.ToHttp(await anagrafiche.DefinizioneAsync(codice, User.IdUtente(), User.IdCommittente(), ct));

    [HttpGet("{codice}/elementi")]
    public async Task<ActionResult<PaginaElenco>> Elenco(string codice, [FromQuery] string? testo,
        [FromQuery] int pagina = 1, [FromQuery] int dimensione = 50, CancellationToken ct = default) =>
        this.ToHttp(await anagrafiche.CercaAsync(codice, testo, pagina, dimensione, User.IdUtente(), User.IdCommittente(), ct));

    [HttpGet("{codice}/elementi/{id:int}")]
    public async Task<ActionResult<IReadOnlyDictionary<string, object?>>> Leggi(string codice, int id, CancellationToken ct) =>
        this.ToHttp(await anagrafiche.LeggiAsync(codice, id, User.IdUtente(), User.IdCommittente(), ct));

    [HttpGet("{codice}/opzioni")]
    public async Task<ActionResult<IReadOnlyList<Opzione>>> Opzioni(string codice, CancellationToken ct) =>
        this.ToHttp(await anagrafiche.OpzioniAsync(codice, User.IdUtente(), User.IdCommittente(), ct));

    [HttpPost("{codice}/elementi")]
    public async Task<ActionResult<int>> Inserisci(string codice, [FromBody] Dictionary<string, JsonElement> valori, CancellationToken ct) =>
        this.ToHttp(await anagrafiche.SalvaAsync(codice, null, valori, User.IdUtente(), User.IdCommittente(), ct));

    [HttpPut("{codice}/elementi/{id:int}")]
    public async Task<ActionResult<int>> Aggiorna(string codice, int id, [FromBody] Dictionary<string, JsonElement> valori, CancellationToken ct) =>
        this.ToHttp(await anagrafiche.SalvaAsync(codice, id, valori, User.IdUtente(), User.IdCommittente(), ct));
}
