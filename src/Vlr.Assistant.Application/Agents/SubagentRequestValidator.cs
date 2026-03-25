using Vlr.Assistant.Application.Configuration;

namespace Vlr.Assistant.Application.Agents;

public sealed class SubagentRequestValidator
{
    private readonly IReadOnlySet<string> _allowedAgents;

    public SubagentRequestValidator(AssistantOptions options)
    {
        _allowedAgents = options.ParseSpawnAgents();
    }

    public SpawnValidationResult Validate(string agent, string mode)
    {
        if (!_allowedAgents.Contains(agent))
        {
            return new SpawnValidationResult { IsValid = false, Error = $"Agent '{agent}' is not allowed." };
        }

        var normalizedMode = mode.Trim().ToLowerInvariant();
        if (normalizedMode != "text_only" && normalizedMode != "text_and_patch_only")
        {
            return new SpawnValidationResult { IsValid = false, Error = $"Mode '{mode}' is not allowed." };
        }

        return new SpawnValidationResult { IsValid = true };
    }
}
