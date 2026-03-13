namespace Vlr.Assistant.Application.Tools;

public sealed class ToolProposal
{
    public string Type { get; init; } = string.Empty;
    public string Tool { get; init; } = string.Empty;
    public Dictionary<string, string> Arguments { get; init; } = new(StringComparer.OrdinalIgnoreCase);
}
