using System.Security.Claims;
using SA.Api.Auth;

namespace SA.Api.Common;

public static class UtenteCorrente
{
    public static int IdUtente(this ClaimsPrincipal user) =>
        int.TryParse(user.FindFirstValue(SaClaims.IdUtente), out var id)
            ? id
            : throw new InvalidOperationException("Token senza id utente.");
}
