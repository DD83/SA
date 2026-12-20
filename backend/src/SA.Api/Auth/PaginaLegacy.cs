using Microsoft.AspNetCore.Authorization;
using SA.Api.Common;
using SA.Application.Funzioni;

namespace SA.Api.Auth;

/// <summary>
/// Permesso come nel vecchio sito: l'utente deve avere "Visualizza" su una funzione
/// (Funzioni/RuoliFunzioni) che punta alla pagina indicata.
/// </summary>
public sealed record PaginaLegacyRequirement(string Pagina) : IAuthorizationRequirement;

public sealed class PaginaLegacyHandler(FunzioniService funzioni) : AuthorizationHandler<PaginaLegacyRequirement>
{
    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, PaginaLegacyRequirement requirement)
    {
        if (context.User.Identity?.IsAuthenticated != true) return;
        if (await funzioni.PuoVisualizzareAsync(context.User.IdUtente(), context.User.IdCommittente(), requirement.Pagina))
            context.Succeed(requirement);
    }
}
