using System.Security.Claims;
using Condo.BuildingBlocks.Application.Abstractions;
using Condo.BuildingBlocks.Authentication.Claims;

namespace Condo.BuildingBlocks.Authentication.CurrentUser;

public sealed class CurrentUser(ClaimsPrincipal principal) : ICurrentUser
{
    public Guid? UserId => Guid.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;
    public string? Email => principal.FindFirstValue(ClaimTypes.Email);
    public IReadOnlyCollection<string> Roles => principal.FindAll(CustomClaimTypes.Roles).Select(x => x.Value).Concat(principal.FindAll(ClaimTypes.Role).Select(x => x.Value)).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
    public bool IsAuthenticated => principal.Identity?.IsAuthenticated ?? false;
}
