using Microsoft.Extensions.DependencyInjection;
using SA.Application.Auth;
using SA.Application.Common;
using SA.Application.Interventi;

namespace SA.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<InterventiService>();
        return services;
    }
}
