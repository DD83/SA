using System.Security.Claims;
using SA.Api.Auth;

namespace SA.Api.Common;

public static class UtenteCorrente
{
    public static int IdUtente(this ClaimsPrincipal user) => Intero(user, SaClaims.IdUtente);

    public static int IdCommittente(this ClaimsPrincipal user) => Intero(user, SaClaims.IdCommittente);

    private static int Intero(ClaimsPrincipal user, string claim) =>
        int.TryParse(user.FindFirstValue(claim), out var id)
            ? id
            : throw new InvalidOperationException($"Token senza {claim}.");
}
