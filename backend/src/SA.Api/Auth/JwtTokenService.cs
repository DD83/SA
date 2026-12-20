using System.Globalization;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using SA.Application.Auth;

namespace SA.Api.Auth;

public static class SaClaims
{
    public const string IdUtente = "id_utente";
    public const string IdRuolo = "id_ruolo";
    public const string CodRuolo = "cod_ruolo";
    public const string Ruolo = "ruolo";
    public const string IdCommittente = "id_committente";
    public const string SiglaCommittente = "sigla_committente";
    public const string IdUtenteCommittente = "id_utente_committente";
    public const string Interno = "interno";
    public const string IdDominio = "id_dominio";
}

public sealed class JwtTokenService(IOptions<JwtOptions> options, TimeProvider clock)
{
    private readonly JwtOptions _options = options.Value;

    public (string Token, DateTimeOffset ExpiresAt) Create(UserSession user)
    {
        var now = clock.GetUtcNow();
        var expires = now.AddMinutes(_options.ExpiresMinutes);
        string I(int v) => v.ToString(CultureInfo.InvariantCulture);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.UserName),
            new(ClaimTypes.Name, user.UserName),
            new(ClaimTypes.GivenName, user.Nome),
            new(ClaimTypes.Surname, user.Cognome),
            new(ClaimTypes.Role, user.CodRuolo),
            new(SaClaims.IdUtente, I(user.IdUtente)),
            new(SaClaims.IdRuolo, I(user.IdRuolo)),
            new(SaClaims.CodRuolo, user.CodRuolo),
            new(SaClaims.Ruolo, user.Ruolo),
            new(SaClaims.IdCommittente, I(user.IdCommittente)),
            new(SaClaims.SiglaCommittente, user.SiglaCommittente),
            new(SaClaims.IdUtenteCommittente, I(user.IdUtenteCommittente)),
            new(SaClaims.Interno, user.Interno ? "true" : "false"),
        };
        if (user.IdDominio is int d) claims.Add(new(SaClaims.IdDominio, I(d)));

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = _options.Issuer,
            Audience = _options.Audience,
            Subject = new ClaimsIdentity(claims),
            NotBefore = now.UtcDateTime,
            IssuedAt = now.UtcDateTime,
            Expires = expires.UtcDateTime,
            SigningCredentials = new SigningCredentials(SigningKey(_options), SecurityAlgorithms.HmacSha256),
        };

        return (new JsonWebTokenHandler().CreateToken(descriptor), expires);
    }

    public static SymmetricSecurityKey SigningKey(JwtOptions o) => new(Encoding.UTF8.GetBytes(o.Key));
}
