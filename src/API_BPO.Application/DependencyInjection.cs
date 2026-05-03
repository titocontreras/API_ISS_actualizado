using Microsoft.Extensions.DependencyInjection;
using API_BPO.Application.Interfaces.Services;
using API_BPO.Application.Services;

namespace API_BPO.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAndroidService, AndroidService>();
        services.AddScoped<IOmnixService, OmnixService>();
        services.AddScoped<IInconcertService, InconcertService>();
        return services;
    }
}
