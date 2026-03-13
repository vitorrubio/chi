using System.Text.Json;
using Vlr.Assistant.Domain.Approvals;
using Vlr.Assistant.Domain.Repositories;

namespace Vlr.Assistant.Infrastructure.Persistence;

public sealed class JsonApprovalRepository : IApprovalRepository
{
    private readonly SemaphoreSlim _syncLock = new(1, 1);
    private readonly string _filePath;
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web) { WriteIndented = true };

    public JsonApprovalRepository(string filePath)
    {
        _filePath = filePath;
    }

    public async Task<ApprovalGrant?> GetGrantAsync(long userId, ApprovalAction action, CancellationToken cancellationToken)
    {
        await _syncLock.WaitAsync(cancellationToken);
        try
        {
            var state = await ReadStateAsync(cancellationToken);
            return state.Grants.FirstOrDefault(item => item.UserId == userId && item.Action == action);
        }
        finally
        {
            _syncLock.Release();
        }
    }

    public async Task UpsertGrantAsync(ApprovalGrant grant, CancellationToken cancellationToken)
    {
        await _syncLock.WaitAsync(cancellationToken);
        try
        {
            var state = await ReadStateAsync(cancellationToken);
            state.Grants.RemoveAll(item => item.UserId == grant.UserId && item.Action == grant.Action);
            state.Grants.Add(grant);
            await WriteStateAsync(state, cancellationToken);
        }
        finally
        {
            _syncLock.Release();
        }
    }

    private async Task<ApprovalState> ReadStateAsync(CancellationToken cancellationToken)
    {
        if (!File.Exists(_filePath))
        {
            return new ApprovalState();
        }

        await using var stream = File.OpenRead(_filePath);
        return await JsonSerializer.DeserializeAsync<ApprovalState>(stream, JsonOptions, cancellationToken) ?? new ApprovalState();
    }

    private async Task WriteStateAsync(ApprovalState state, CancellationToken cancellationToken)
    {
        var directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        await using var stream = File.Create(_filePath);
        await JsonSerializer.SerializeAsync(stream, state, JsonOptions, cancellationToken);
    }

    private sealed class ApprovalState
    {
        public List<ApprovalGrant> Grants { get; init; } = [];
    }
}
