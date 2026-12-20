using Microsoft.Extensions.DependencyInjection;
using SA.Application.Auth;
using SA.Infrastructure.Auth;
using SA.Infrastructure.Data;

namespace SA.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<ISqlConnectionFactory, SqlConnectionFactory>();
        services.AddScoped<ILoginRepository, SqlLoginRepository>();
        return services;
    }
}
