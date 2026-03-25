namespace Vlr.Assistant.Application.Policies;

public sealed class SandboxCheckResult
{
    public bool IsAllowed { get; init; }
    public string? NormalizedPath { get; init; }
    public string Reason { get; init; } = string.Empty;
}
