namespace SA.Api.Common;

/// <summary>
/// Modalità "sola lettura" (Sa:SolaLettura=true): l'API rifiuta ogni richiesta che potrebbe scrivere
/// sul database o sull'archivio allegati. Serve per provare il nuovo codice sul database di Produzione.
/// Resta permesso solo il login, che legge l'utente tramite up_Login.
/// </summary>
public static class SolaLettura
{
    public const string Chiave = "Sa:SolaLettura";
    public const string Header = "X-SA-Sola-Lettura";

    private static readonly string[] PercorsiPermessi = ["/api/auth/login"];

    public static IApplicationBuilder UseSolaLettura(this IApplicationBuilder app, IConfiguration config)
    {
        if (!config.GetValue<bool>(Chiave))
            return app;

        return app.Use(async (ctx, next) =>
        {
            ctx.Response.Headers[Header] = "true";
            var m = ctx.Request.Method;
            var lettura = HttpMethods.IsGet(m) || HttpMethods.IsHead(m) || HttpMethods.IsOptions(m);
            var permesso = PercorsiPermessi.Any(p => ctx.Request.Path.Equals(p, StringComparison.OrdinalIgnoreCase));
            if (lettura || permesso)
            {
                await next(ctx);
                return;
            }

            ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
            await Results.Problem(
                title: "Modalità sola lettura",
                detail: "Questa installazione è in sola lettura: le modifiche sono disattivate.",
                statusCode: StatusCodes.Status403Forbidden).ExecuteAsync(ctx);
        });
    }
}
