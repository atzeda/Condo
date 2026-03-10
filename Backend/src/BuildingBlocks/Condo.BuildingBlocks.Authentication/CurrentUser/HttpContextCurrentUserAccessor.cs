using Condo.BuildingBlocks.Application.Abstractions;
using Microsoft.AspNetCore.Http;

namespace Condo.BuildingBlocks.Authentication.CurrentUser;

public sealed class HttpContextCurrentUserAccessor(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    private ICurrentUser Current => new CurrentUser(httpContextAccessor.HttpContext?.User ?? new System.Security.Claims.ClaimsPrincipal());
    public Guid? UserId => Current.UserId;
    public string? Email => Current.Email;
    public IReadOnlyCollection<string> Roles => Current.Roles;
    public bool IsAuthenticated => Current.IsAuthenticated;
}
