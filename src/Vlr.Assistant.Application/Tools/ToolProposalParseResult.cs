namespace Vlr.Assistant.Application.Tools;

public sealed class ToolProposalParseResult
{
    public bool IsValid { get; init; }
    public string Error { get; init; } = string.Empty;
    public ToolProposal? Proposal { get; init; }
}
