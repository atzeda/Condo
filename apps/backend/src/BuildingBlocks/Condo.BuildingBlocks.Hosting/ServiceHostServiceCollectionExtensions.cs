using Condo.BuildingBlocks.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Condo.BuildingBlocks.Hosting;

public static class ServiceHostServiceCollectionExtensions
{
    public static IServiceCollection AddServiceHost(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddControllers();
        services.AddGrpc();
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();
        services.AddProblemDetails();
        services.AddHealthChecks();
        services.AddCondoAuthenticationCore(configuration);

        services.Configure<ApiBehaviorOptions>(options =>
        {
            options.SuppressMapClientErrors = false;
        });

        return services;
    }
}
