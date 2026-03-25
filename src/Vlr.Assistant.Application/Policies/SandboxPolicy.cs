using Vlr.Assistant.Application.Configuration;

namespace Vlr.Assistant.Application.Policies;

public sealed class SandboxPolicy
{
    private readonly IReadOnlyList<string> _allowedRoots;
    private readonly StringComparison _comparison;

    public SandboxPolicy(AssistantOptions options)
    {
        _allowedRoots = options.ParseAllowedRoots()
            .Select(Path.GetFullPath)
            .Select(path => path.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar))
            .ToArray();
        _comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
    }

    public SandboxCheckResult EnsureAllowed(string candidatePath)
    {
        if (string.IsNullOrWhiteSpace(candidatePath))
        {
            return new SandboxCheckResult
            {
                IsAllowed = false,
                Reason = "Path is required."
            };
        }

        var fullPath = Path.GetFullPath(candidatePath)
            .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

        foreach (var root in _allowedRoots)
        {
            if (string.Equals(fullPath, root, _comparison))
            {
                return new SandboxCheckResult { IsAllowed = true, NormalizedPath = fullPath, Reason = "Allowed root." };
            }

            var rootPrefix = root + Path.DirectorySeparatorChar;
            if (fullPath.StartsWith(rootPrefix, _comparison))
            {
                return new SandboxCheckResult { IsAllowed = true, NormalizedPath = fullPath, Reason = "Allowed path." };
            }
        }

        return new SandboxCheckResult
        {
            IsAllowed = false,
            NormalizedPath = fullPath,
            Reason = "Path is outside allowed roots."
        };
    }
}
