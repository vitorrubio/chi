namespace Vlr.Assistant.Application.Abstractions;

public interface IDirectoryMapGenerator
{
    Task GenerateAsync(IReadOnlyList<string> allowedRoots, int maxDepth, string outputPath, CancellationToken cancellationToken);
}
