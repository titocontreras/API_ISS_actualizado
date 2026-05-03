using API_BPO.Application.Interfaces.Repositories;
using API_BPO.Application.Interfaces.Services;
using API_BPO.Infrastructure.Data;
using API_BPO.Infrastructure.Repositories;
using API_BPO.Infrastructure.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace API_BPO.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Connection factory (SQL Server con pooling nativo de Microsoft.Data.SqlClient)
        services.AddSingleton<DbConnectionFactory>();

        // Repositories
        services.AddScoped<IAndroidRepository, AndroidRepository>();
        services.AddScoped<IOmnixRepository, OmnixRepository>();
        services.AddScoped<IInconcertRepository, InconcertRepository>();

        // Security
        services.AddSingleton<ITokenService, JwtTokenService>();

        return services;
    }
}
