using Vlr.Assistant.Domain.Approvals;

namespace Vlr.Assistant.Application.Policies;

public sealed class PendingApproval
{
    public string Token { get; init; } = string.Empty;
    public long UserId { get; init; }
    public ApprovalAction Action { get; init; }
    public DateTimeOffset ExpiresAtUtc { get; init; }
}
