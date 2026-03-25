namespace Vlr.Assistant.Application.Agents;

public sealed class RouteInputResult
{
    public bool Routed { get; init; }
    public Guid? SessionId { get; init; }
    public string Agent { get; init; } = string.Empty;
    public string Input { get; init; } = string.Empty;
}
