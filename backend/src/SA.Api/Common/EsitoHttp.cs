using Microsoft.AspNetCore.Mvc;
using SA.Application.Common;

namespace SA.Api.Common;

public static class EsitoHttp
{
    public static IActionResult ToHttp(this ControllerBase c, Esito esito) => esito.Errore switch
    {
        null => c.NoContent(),
        TipoErrore.NonTrovato => c.Problem(statusCode: StatusCodes.Status404NotFound, title: esito.Messaggio),
        TipoErrore.NonAutorizzato => c.Problem(statusCode: StatusCodes.Status403Forbidden, title: esito.Messaggio),
        _ => c.Problem(statusCode: StatusCodes.Status422UnprocessableEntity, title: esito.Messaggio),
    };

    public static ActionResult<T> ToHttp<T>(this ControllerBase c, Esito<T> esito) => esito.Errore is null
        ? c.Ok(esito.Valore)
        : (ActionResult)c.ToHttp(esito.SenzaValore());
}
