using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SA.Api.Common;
using SA.Application.Interventi;

namespace SA.Api.Controllers;

/// <summary>
/// API per l'app delle squadre. Sostituisce ServiceNotifica e ServiceSversamento (SettaArrivoSulPosto, SettaTermineChiamata).
/// </summary>
[ApiController]
[Authorize]
[Route("api/interventi")]
public sealed class InterventiController(InterventiService interventi) : ControllerBase
{
    public sealed record PresaInCaricoRequest(string? Dispositivo);

    public sealed record TappaRequest(string? Protocollo, DateTime? Quando, double? Latitudine, double? Longitudine);

    [HttpGet("notifiche")]
    public async Task<IReadOnlyList<Notifica>> Notifiche(CancellationToken ct) =>
        await interventi.NotificheAsync(User.IdUtente(), ct);

    [HttpGet("notifiche/conteggio")]
    public async Task<object> Conteggio(CancellationToken ct) =>
        new { numero = await interventi.ContaNotificheAsync(User.IdUtente(), ct) };

    [HttpPost("notifiche/{idNotifica:int}/presa-in-carico")]
    public async Task<IActionResult> PrendiInCarico(int idNotifica, [FromBody] PresaInCaricoRequest body, CancellationToken ct) =>
        this.ToHttp(await interventi.PrendiInCaricoAsync(idNotifica, User.IdUtente(), body.Dispositivo, ct));

    [HttpDelete("notifiche/{idNotifica:int}/presa-in-carico")]
    public async Task<IActionResult> AnnullaPresaInCarico(int idNotifica, CancellationToken ct) =>
        this.ToHttp(await interventi.AnnullaPresaInCaricoAsync(idNotifica, User.IdUtente(), ct));

    [HttpPost("arrivo")]
    public Task<IActionResult> Arrivo([FromBody] TappaRequest body, CancellationToken ct) =>
        Registra(TappaIntervento.Arrivo, body, ct);

    [HttpPost("termine-lavori")]
    public Task<IActionResult> TermineLavori([FromBody] TappaRequest body, CancellationToken ct) =>
        Registra(TappaIntervento.TermineLavori, body, ct);

    private async Task<IActionResult> Registra(TappaIntervento tappa, TappaRequest body, CancellationToken ct)
    {
        Posizione? posizione = body is { Latitudine: double lat, Longitudine: double lng } ? new(lat, lng) : null;
        return this.ToHttp(await interventi.RegistraAsync(tappa, body.Protocollo, User.IdUtente(), body.Quando, posizione, ct));
    }
}
