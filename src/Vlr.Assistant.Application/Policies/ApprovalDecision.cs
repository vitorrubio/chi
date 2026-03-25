namespace Vlr.Assistant.Application.Policies;

public sealed class ApprovalDecision
{
    public bool IsApproved { get; init; }
    public bool RequiresConfirmation { get; init; }
    public string Message { get; init; } = string.Empty;
    public string? ConfirmToken { get; init; }
}
