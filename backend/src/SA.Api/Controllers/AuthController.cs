using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SA.Api.Auth;
using SA.Application.Auth;

namespace SA.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(IAuthService auth, JwtTokenService tokens, ILogger<AuthController> logger) : ControllerBase
{
    public sealed record LoginRequest(string? UserName, string? Password, int? IdUtenteCommittente);

    public sealed record UserDto(
        string UserName, string Nome, string Cognome,
        int IdRuolo, string CodRuolo, string Ruolo,
        int IdCommittente, string SiglaCommittente, int IdUtenteCommittente,
        bool Interno, int? IdDominio);

    public sealed record LoginResponse(string Token, DateTimeOffset ExpiresAt, bool Benvenuto, UserDto User);

    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitPolicies.Login)]
    [ProducesResponseType<LoginResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        var user = await auth.AuthenticateAsync(request.UserName, request.Password, request.IdUtenteCommittente, ct);
        if (user is null)
        {
            logger.LogInformation("Login fallito per {UserName}", request.UserName);
            return Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Credenziali non valide");
        }

        var (token, expiresAt) = tokens.Create(user);
        return Ok(new LoginResponse(token, expiresAt, user.Benvenuto, new UserDto(
            user.UserName, user.Nome, user.Cognome, user.IdRuolo, user.CodRuolo, user.Ruolo,
            user.IdCommittente, user.SiglaCommittente, user.IdUtenteCommittente, user.Interno, user.IdDominio)));
    }

    [HttpGet("me")]
    [Authorize]
    public ActionResult<UserDto> Me()
    {
        string C(string type) => User.FindFirstValue(type) ?? string.Empty;
        int N(string type) => int.TryParse(C(type), out var v) ? v : 0;

        return new UserDto(
            C(ClaimTypes.Name), C(ClaimTypes.GivenName), C(ClaimTypes.Surname),
            N(SaClaims.IdRuolo), C(SaClaims.CodRuolo), C(SaClaims.Ruolo),
            N(SaClaims.IdCommittente), C(SaClaims.SiglaCommittente), N(SaClaims.IdUtenteCommittente),
            C(SaClaims.Interno) == "true",
            int.TryParse(C(SaClaims.IdDominio), out var d) ? d : null);
    }
}
