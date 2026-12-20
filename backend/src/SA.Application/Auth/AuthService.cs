namespace SA.Application.Auth;

public interface IAuthService
{
    Task<UserSession?> AuthenticateAsync(string? userName, string? password, int? idUtenteCommittente, CancellationToken ct = default);
}

/// <summary>
/// Login applicativo. A differenza del vecchio SicurezzaUtente.Autentica non esiste
/// alcuna password "passepartout": ogni utente si autentica solo con le proprie credenziali.
/// </summary>
public sealed class AuthService(ILoginRepository repository) : IAuthService
{
    public const int MaxFieldLength = 256;

    public async Task<UserSession?> AuthenticateAsync(string? userName, string? password, int? idUtenteCommittente, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrEmpty(password))
            return null;
        if (userName.Length > MaxFieldLength || password.Length > MaxFieldLength)
            return null;

        return await repository.FindUserAsync(userName.Trim(), password, idUtenteCommittente ?? 0, ct);
    }
}
