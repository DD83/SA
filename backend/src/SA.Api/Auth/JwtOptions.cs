using System.ComponentModel.DataAnnotations;

namespace SA.Api.Auth;

public sealed class JwtOptions
{
    public const string Section = "Jwt";

    [Required] public string Issuer { get; set; } = "SA";
    [Required] public string Audience { get; set; } = "SA";

    /// <summary>Chiave di firma, almeno 32 caratteri. In produzione: variabile d'ambiente Jwt__Key.</summary>
    [Required, MinLength(32)] public string Key { get; set; } = string.Empty;

    [Range(5, 24 * 60)] public int ExpiresMinutes { get; set; } = 8 * 60;
}
