using Condo.Modules.Identity.Application.Assignments.AssignOwnerToUnit;
using Condo.Modules.Identity.Application.Assignments.AssignTenantToUnit;
using Condo.Modules.Identity.Application.Assignments.ListUnitAssignments;
using Condo.Modules.Identity.Application.Invitations.AcceptInvitation;
using Condo.Modules.Identity.Application.Invitations.CreateInvitation;
using Condo.Modules.Identity.Application.Invitations.ListInvitationsByBuilding;
using Condo.Modules.Identity.Application.Memberships.ListBuildingMemberships;
using Microsoft.Extensions.DependencyInjection;

namespace Condo.Modules.Identity.Application;

public static class IdentityApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddIdentityApplication(this IServiceCollection services)
    {
        services.AddScoped<CreateInvitationHandler>();
        services.AddScoped<ListInvitationsByBuildingHandler>();
        services.AddScoped<AcceptInvitationHandler>();
        services.AddScoped<AssignOwnerToUnitHandler>();
        services.AddScoped<AssignTenantToUnitHandler>();
        services.AddScoped<ListUnitAssignmentsHandler>();
        services.AddScoped<ListBuildingMembershipsHandler>();
        return services;
    }
}
