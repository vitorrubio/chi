using Vlr.Assistant.Application.Abstractions;
using Vlr.Assistant.Application.Configuration;

namespace Vlr.Assistant.Host;

public sealed class Worker : BackgroundService
{
    private static readonly TimeSpan IdleDelay = TimeSpan.FromMinutes(5);
    private readonly ILogger<Worker> _logger;
    private readonly AssistantOptions _options;
    private readonly IDirectoryMapGenerator _directoryMapGenerator;

    public Worker(
        ILogger<Worker> logger,
        AssistantOptions options,
        IDirectoryMapGenerator directoryMapGenerator)
    {
        _logger = logger;
        _options = options;
        _directoryMapGenerator = directoryMapGenerator;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var allowedRoots = _options.ParseAllowedRoots();
        if (allowedRoots.Count == 0)
        {
            _logger.LogWarning("No ALLOWED_PROJECT_ROOTS configured. Sandbox will reject all file operations.");
        }
        else
        {
            await _directoryMapGenerator.GenerateAsync(
                allowedRoots,
                _options.DirmapDepth,
                _options.DirmapOutput,
                stoppingToken);
            _logger.LogInformation("Allowed roots map generated at {OutputPath}.", _options.DirmapOutput);
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(IdleDelay, stoppingToken);
        }
    }
}
