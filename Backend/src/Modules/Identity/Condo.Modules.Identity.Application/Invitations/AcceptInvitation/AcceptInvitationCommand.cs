namespace Condo.Modules.Identity.Application.Invitations.AcceptInvitation;

public sealed record AcceptInvitationCommand(string Code, string Email);
