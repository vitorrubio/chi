using Vlr.Assistant.Domain.Approvals;

namespace Vlr.Assistant.Domain.Repositories;

public interface IApprovalRepository
{
    Task<ApprovalGrant?> GetGrantAsync(long userId, ApprovalAction action, CancellationToken cancellationToken);
    Task UpsertGrantAsync(ApprovalGrant grant, CancellationToken cancellationToken);
}
