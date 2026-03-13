namespace Vlr.Assistant.Application.Agents;

public sealed class SpawnValidationResult
{
    public bool IsValid { get; init; }
    public string Error { get; init; } = string.Empty;
}
