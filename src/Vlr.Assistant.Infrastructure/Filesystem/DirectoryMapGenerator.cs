using System.Text;
using Vlr.Assistant.Application.Abstractions;

namespace Vlr.Assistant.Infrastructure.Filesystem;

public sealed class DirectoryMapGenerator : IDirectoryMapGenerator
{
    public async Task GenerateAsync(IReadOnlyList<string> allowedRoots, int maxDepth, string outputPath, CancellationToken cancellationToken)
    {
        var sb = new StringBuilder();
        sb.AppendLine("# Allowed Roots Map");
        sb.AppendLine();
        sb.AppendLine($"Generated at UTC: {DateTimeOffset.UtcNow:O}");
        sb.AppendLine();

        foreach (var root in allowedRoots)
        {
            var normalizedRoot = Path.GetFullPath(root);
            sb.AppendLine($"## `{normalizedRoot}`");
            sb.AppendLine();
            sb.AppendLine("```text");
            if (!Directory.Exists(normalizedRoot))
            {
                sb.AppendLine("[missing]");
            }
            else
            {
                sb.AppendLine(Path.GetFileName(normalizedRoot.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)));
                WalkDirectory(sb, normalizedRoot, currentDepth: 0, maxDepth);
            }
            sb.AppendLine("```");
            sb.AppendLine();
        }

        var outputDirectory = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrWhiteSpace(outputDirectory))
        {
            Directory.CreateDirectory(outputDirectory);
        }

        await File.WriteAllTextAsync(outputPath, sb.ToString(), cancellationToken);
    }

    private static void WalkDirectory(StringBuilder sb, string directoryPath, int currentDepth, int maxDepth)
    {
        if (maxDepth > 0 && currentDepth >= maxDepth)
        {
            return;
        }

        var nextDepth = currentDepth + 1;
        var indent = new string(' ', nextDepth * 2);

        IEnumerable<string> directories;
        IEnumerable<string> files;
        try
        {
            directories = Directory.EnumerateDirectories(directoryPath).OrderBy(path => path, StringComparer.OrdinalIgnoreCase);
            files = Directory.EnumerateFiles(directoryPath).OrderBy(path => path, StringComparer.OrdinalIgnoreCase);
        }
        catch
        {
            sb.AppendLine($"{indent}[inaccessible]");
            return;
        }

        foreach (var directory in directories)
        {
            var name = Path.GetFileName(directory);
            sb.AppendLine($"{indent}{name}/");
            WalkDirectory(sb, directory, nextDepth, maxDepth);
        }

        foreach (var file in files)
        {
            var name = Path.GetFileName(file);
            sb.AppendLine($"{indent}{name}");
        }
    }
}
