using Microsoft.AspNetCore.Authorization;
using SA.Api.Common;
using SA.Application.Funzioni;

namespace SA.Api.Auth;

/// <summary>
/// Permesso come nel vecchio sito: l'utente deve avere "Visualizza" su una funzione
/// (Funzioni/RuoliFunzioni) che punta alla pagina indicata.
/// </summary>
public sealed record PaginaLegacyRequirement(params string[] Pagine) : IAuthorizationRequirement;

public sealed class PaginaLegacyHandler(FunzioniService funzioni) : AuthorizationHandler<PaginaLegacyRequirement>
{
    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, PaginaLegacyRequirement requirement)
    {
        if (context.User.Identity?.IsAuthenticated != true) return;
        foreach (var pagina in requirement.Pagine)
        {
            if (await funzioni.PuoVisualizzareAsync(context.User.IdUtente(), context.User.IdCommittente(), pagina))
            {
                context.Succeed(requirement);
                return;
            }
        }
    }
}
