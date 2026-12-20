namespace SA.Application.Auth;

/// <summary>
/// Dati dell'utente autenticato, come restituiti dalla stored procedure legacy <c>up_Login</c>.
/// </summary>
public sealed record UserSession(
    int IdUtente,
    string UserName,
    string Nome,
    string Cognome,
    int IdRuolo,
    string CodRuolo,
    string Ruolo,
    int IdCommittente,
    string SiglaCommittente,
    int IdUtenteCommittente,
    bool Interno,
    int? IdDominio,
    bool Benvenuto);
