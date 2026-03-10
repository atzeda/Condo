using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Condo.BuildingBlocks.Application.Abstractions;
using Condo.BuildingBlocks.Authentication.Authorization;
using Condo.BuildingBlocks.Authentication.Claims;
using Condo.BuildingBlocks.Authentication.CurrentUser;
using Microsoft.AspNetCore.Authorization;

namespace Condo.BuildingBlocks.Authentication;

public static class AuthenticationServiceCollectionExtensions
{
    public static IServiceCollection AddCondoAuthenticationCore(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, HttpContextCurrentUserAccessor>();
        services.AddAuthentication("DevBearer").AddScheme<Microsoft.AspNetCore.Authentication.AuthenticationSchemeOptions, DevAuthenticationHandler>("DevBearer", _ => { });
        services.AddAuthorization(options =>
        {
            options.AddPolicy(PolicyNames.RequireAdmin, policy => policy.RequireRole(CustomRoleNames.Admin));
            options.AddPolicy(PolicyNames.RequireBuildingManager, policy => policy.RequireRole(CustomRoleNames.BuildingManager, CustomRoleNames.Admin));
            options.AddPolicy(PolicyNames.RequireOwner, policy => policy.RequireRole(CustomRoleNames.Owner, CustomRoleNames.Admin));
            options.AddPolicy(PolicyNames.RequireTenant, policy => policy.RequireRole(CustomRoleNames.Tenant, CustomRoleNames.Admin));
            options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
        });
        return services;
    }
}
