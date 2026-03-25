using Vlr.Assistant.Domain.Approvals;
using Vlr.Assistant.Domain.Repositories;

namespace Vlr.Assistant.UnitTests.TestDoubles;

internal sealed class InMemoryApprovalRepository : IApprovalRepository
{
    private readonly List<ApprovalGrant> _grants = [];

    public Task<ApprovalGrant?> GetGrantAsync(long userId, ApprovalAction action, CancellationToken cancellationToken)
    {
        return Task.FromResult(_grants.FirstOrDefault(item => item.UserId == userId && item.Action == action));
    }

    public Task UpsertGrantAsync(ApprovalGrant grant, CancellationToken cancellationToken)
    {
        _grants.RemoveAll(item => item.UserId == grant.UserId && item.Action == grant.Action);
        _grants.Add(grant);
        return Task.CompletedTask;
    }
}
