using SA.Application.Auth;

namespace SA.Tests;

internal sealed class FakeLoginRepository : ILoginRepository
{
    public const string ValidUser = "mario";
    public const string ValidPassword = "Segreta1!";

    public int Calls { get; private set; }
    public string? LastUser { get; private set; }
    public int LastCommittente { get; private set; }

    public Task<UserSession?> FindUserAsync(string userName, string password, int idUtenteCommittente, CancellationToken ct)
    {
        Calls++;
        LastUser = userName;
        LastCommittente = idUtenteCommittente;

        UserSession? user = userName == ValidUser && password == ValidPassword
            ? new UserSession(7, userName, "Mario", "Rossi", 2, "ADM", "Amministratore", 1, "SA", 11, true, null, false)
            : null;
        return Task.FromResult(user);
    }
}
