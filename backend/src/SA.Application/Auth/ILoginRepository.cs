namespace SA.Application.Auth;

public interface ILoginRepository
{
    /// <summary>
    /// Verifica le credenziali sul database. Restituisce null se non sono valide.
    /// </summary>
    /// <param name="idUtenteCommittente">Committente scelto in un accesso precedente (0 se nessuno).</param>
    Task<UserSession?> FindUserAsync(string userName, string password, int idUtenteCommittente, CancellationToken ct);
}
