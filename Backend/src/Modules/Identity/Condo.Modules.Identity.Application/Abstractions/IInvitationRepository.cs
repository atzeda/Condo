using Condo.Modules.Identity.Contracts.Invitations;
using Condo.Modules.Identity.Domain.Invitations;

namespace Condo.Modules.Identity.Application.Abstractions;

public interface IInvitationRepository
{
    Task AddAsync(Invitation invitation, CancellationToken cancellationToken = default);
    Task<Invitation?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<InvitationDto>> ListByBuildingIdAsync(Guid buildingId, CancellationToken cancellationToken = default);
    Task<bool> ExistsPendingAsync(Guid buildingId, string email, InvitationRole role, CancellationToken cancellationToken = default);
    Task UpdateAsync(Invitation invitation, CancellationToken cancellationToken = default);
}
