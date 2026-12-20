using Microsoft.Extensions.DependencyInjection;
using SA.Application.Allegati;
using SA.Application.Auth;
using SA.Application.CentraleOperativa;
using SA.Application.Common;
using SA.Application.Interventi;
using SA.Application.Funzioni;
using SA.Application.Anagrafiche;
using SA.Application.InterventiAperti;
using SA.Application.Fornitori;
using SA.Application.Strade;
using SA.Application.Tariffari;
using SA.Application.Utenti;
using SA.Application.Assicurazioni;
using SA.Application.Soggetti;

namespace SA.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<InterventiService>();
        services.AddScoped<AllegatiService>();
        services.AddScoped<CentraleOperativaService>();
        services.AddScoped<FunzioniService>();
        services.AddScoped<AnagraficheService>();
        services.AddScoped<InterventiApertiService>();
        services.AddScoped<FornitoriService>();
        services.AddScoped<VeicoliFornitoriService>();
        services.AddScoped<StradeService>();
        services.AddScoped<TariffariService>();
        services.AddScoped<UtentiService>();
        services.AddScoped<AssicurazioniService>();
        services.AddScoped<AccessoSoggetti>();
        services.AddScoped<SoggettiService>();
        return services;
    }
}
