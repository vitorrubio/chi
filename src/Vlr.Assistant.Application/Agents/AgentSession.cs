namespace Vlr.Assistant.Application.Agents;

public sealed class AgentSession
{
    public Guid SessionId { get; init; }
    public long UserId { get; init; }
    public string Agent { get; init; } = string.Empty;
    public bool IsWaitingUserInput { get; set; }
    public string PendingQuestion { get; set; } = string.Empty;
    public DateTimeOffset UpdatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}
