namespace SA.Api.Auth;

public static class RateLimitPolicies
{
    /// <summary>Limita i tentativi di login per indirizzo IP (protezione da brute force).</summary>
    public const string Login = "login";
}
