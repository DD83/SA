using Microsoft.Extensions.DependencyInjection;
using SA.Application.Auth;
using SA.Infrastructure.Auth;
using SA.Infrastructure.Data;
using SA.Application.Interventi;
using SA.Infrastructure.Interventi;

namespace SA.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<ISqlConnectionFactory, SqlConnectionFactory>();
        services.AddScoped<ILoginRepository, SqlLoginRepository>();
        services.AddScoped<IInterventiRepository, SqlInterventiRepository>();
        return services;
    }
}
