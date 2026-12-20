using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SA.Application.Allegati;
using SA.Infrastructure.Allegati;
using SA.Application.CentraleOperativa;
using SA.Infrastructure.CentraleOperativa;
using SA.Application.Auth;
using SA.Infrastructure.Auth;
using SA.Infrastructure.Data;
using SA.Application.Funzioni;
using SA.Infrastructure.Funzioni;
using SA.Application.Anagrafiche;
using SA.Infrastructure.Anagrafiche;
using SA.Application.InterventiAperti;
using SA.Infrastructure.InterventiAperti;
using SA.Application.Fornitori;
using SA.Infrastructure.Fornitori;
using SA.Application.Strade;
using SA.Infrastructure.Strade;
using SA.Application.Tariffari;
using SA.Infrastructure.Tariffari;
using SA.Application.Utenti;
using SA.Infrastructure.Utenti;
using SA.Application.Assicurazioni;
using SA.Infrastructure.Assicurazioni;
using SA.Application.Soggetti;
using SA.Infrastructure.Soggetti;
using SA.Application.Interventi;
using SA.Infrastructure.Interventi;

namespace SA.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<ISqlConnectionFactory, SqlConnectionFactory>();
        services.AddScoped<ILoginRepository, SqlLoginRepository>();
        services.AddScoped<IInterventiRepository, SqlInterventiRepository>();
        services.AddScoped<IAllegatiRepository, SqlAllegatiRepository>();
        services.AddScoped<ICentraleOperativaRepository, SqlCentraleOperativaRepository>();
        services.AddMemoryCache();
        services.AddScoped<IFunzioniRepository, SqlFunzioniRepository>();
        services.AddScoped<IAnagraficheRepository, SqlAnagraficheRepository>();
        services.AddScoped<IInterventiApertiRepository, SqlInterventiApertiRepository>();
        services.AddScoped<IFornitoriRepository, SqlFornitoriRepository>();
        services.AddScoped<IVeicoliFornitoriRepository, SqlVeicoliFornitoriRepository>();
        services.AddScoped<IStradeRepository, SqlStradeRepository>();
        services.AddScoped<ITariffariRepository, SqlTariffariRepository>();
        services.AddScoped<IUtentiRepository, SqlUtentiRepository>();
        services.AddScoped<IAssicurazioniRepository, SqlAssicurazioniRepository>();
        services.AddScoped<ISoggettiRepository, SqlSoggettiRepository>();

        var allegati = configuration.GetSection(AllegatiOptions.Section).Get<AllegatiOptions>() ?? new AllegatiOptions();
        services.AddSingleton(allegati);
        if (string.Equals(allegati.Archivio, "Cartella", StringComparison.OrdinalIgnoreCase))
            services.AddSingleton<IArchivioFile, ArchivioCartella>();
        else
            services.AddSingleton<IArchivioFile, ArchivioAzure>();

        return services;
    }
}
