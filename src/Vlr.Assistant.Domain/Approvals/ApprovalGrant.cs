namespace Vlr.Assistant.Domain.Approvals;

public sealed class ApprovalGrant
{
    public long UserId { get; init; }
    public ApprovalAction Action { get; init; }
    public DateTimeOffset ApprovedAtUtc { get; init; }
}
