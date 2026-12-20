using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SA.Api.Common;
using SA.Application.Allegati;

namespace SA.Api.Controllers;

/// <summary>Upload di foto e documenti dall'app. Sostituisce ServiceMIMEAllegati.</summary>
[ApiController]
[Authorize]
[Route("api/allegati")]
public sealed class AllegatiController(AllegatiService allegati) : ControllerBase
{
    [HttpPost("sversamento")]
    [RequestSizeLimit(AllegatiService.DimensioneMassima + 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = AllegatiService.DimensioneMassima + 1024 * 1024)]
    public async Task<IActionResult> Sversamento([FromForm] string? protocollo, IFormFile? file, CancellationToken ct)
    {
        if (file is null)
            return Problem(statusCode: StatusCodes.Status422UnprocessableEntity, title: "Nessun file inviato.");

        await using var stream = file.OpenReadStream();
        var (esito, id) = await allegati.AggiungiASversamentoAsync(
            new NuovoAllegato(protocollo, file.FileName, file.ContentType, file.Length, stream), User.IdUtente(), ct);

        return esito.Ok ? Ok(new { idRisorsa = id }) : this.ToHttp(esito);
    }
}
