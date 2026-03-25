namespace Vlr.Assistant.Application.Configuration;

public sealed class AssistantOptions
{
    public string TelegramBotToken { get; set; } = string.Empty;
    public string AllowedUserIds { get; set; } = string.Empty;
    public bool RequirePassphrase { get; set; } = true;
    public string BotPassphrase { get; set; } = string.Empty;
    public int ConfirmTtlSeconds { get; set; } = 60;
    public string AllowedProjectRoots { get; set; } = string.Empty;
    public string ApprovalStorePath { get; set; } = "/app/data/approvals.json";
    public string DirmapOutput { get; set; } = "/app/docs/allowed-roots-map.md";
    public int DirmapDepth { get; set; } = 0;
    public string SpawnAgents { get; set; } = "claude,codex,gemini,groq,opencode,manus";

    public IReadOnlyList<long> ParseAllowedUserIds()
    {
        return AllowedUserIds
            .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(value => long.TryParse(value, out var parsed) ? parsed : -1)
            .Where(value => value > 0)
            .ToArray();
    }

    public IReadOnlyList<string> ParseAllowedRoots()
    {
        return AllowedProjectRoots
            .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(NormalizePath)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    public IReadOnlySet<string> ParseSpawnAgents()
    {
        return SpawnAgents
            .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(value => value.ToLowerInvariant())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
    }

    private static string NormalizePath(string path)
    {
        return path.Trim().TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
    }
}
