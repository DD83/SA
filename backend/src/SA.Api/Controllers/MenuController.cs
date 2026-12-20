using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SA.Api.Common;
using SA.Application.Funzioni;

namespace SA.Api.Controllers;

/// <summary>Menu dell'utente letto dalle tabelle Funzioni/RuoliFunzioni del vecchio sistema.</summary>
[ApiController]
[Authorize]
[Route("api/menu")]
public sealed class MenuController(FunzioniService funzioni) : ControllerBase
{
    [HttpGet]
    public Task<MenuUtente> Get(CancellationToken ct) =>
        funzioni.MenuAsync(User.IdUtente(), User.IdCommittente(), ct);
}
