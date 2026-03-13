using System.Collections.Concurrent;
using Vlr.Assistant.Application.Configuration;
using Vlr.Assistant.Domain.Approvals;
using Vlr.Assistant.Domain.Repositories;

namespace Vlr.Assistant.Application.Policies;

public sealed class ApprovalPolicy
{
    private readonly IApprovalRepository _approvalRepository;
    private readonly TimeSpan _confirmTtl;
    private readonly ConcurrentDictionary<string, PendingApproval> _pendingApprovals = new();

    public ApprovalPolicy(IApprovalRepository approvalRepository, AssistantOptions options)
    {
        _approvalRepository = approvalRepository;
        _confirmTtl = TimeSpan.FromSeconds(Math.Max(5, options.ConfirmTtlSeconds));
    }

    public async Task<ApprovalDecision> EvaluateAsync(
        long userId,
        ApprovalAction action,
        bool isGitRepository,
        CancellationToken cancellationToken)
    {
        var grant = await _approvalRepository.GetGrantAsync(userId, action, cancellationToken);
        if (grant is not null)
        {
            return new ApprovalDecision
            {
                IsApproved = true,
                RequiresConfirmation = false,
                Message = "Action already approved for this user."
            };
        }

        var token = GetOrCreatePendingToken(userId, action);
        var backupMessage = isGitRepository ? string.Empty : " Target is not a git repository; backup is recommended.";
        return new ApprovalDecision
        {
            IsApproved = false,
            RequiresConfirmation = true,
            ConfirmToken = token,
            Message = $"Approval required. Run /confirm {token}.{backupMessage}"
        };
    }

    public async Task<ApprovalDecision> ConfirmAsync(long userId, string token, CancellationToken cancellationToken)
    {
        RemoveExpiredPending();
        if (!_pendingApprovals.TryGetValue(token, out var pending))
        {
            return new ApprovalDecision
            {
                IsApproved = false,
                RequiresConfirmation = false,
                Message = "Invalid confirmation token."
            };
        }

        if (pending.UserId != userId)
        {
            return new ApprovalDecision
            {
                IsApproved = false,
                RequiresConfirmation = false,
                Message = "Token belongs to a different user."
            };
        }

        if (pending.ExpiresAtUtc < DateTimeOffset.UtcNow)
        {
            _pendingApprovals.TryRemove(token, out _);
            return new ApprovalDecision
            {
                IsApproved = false,
                RequiresConfirmation = false,
                Message = "Confirmation token expired."
            };
        }

        await _approvalRepository.UpsertGrantAsync(
            new ApprovalGrant
            {
                UserId = userId,
                Action = pending.Action,
                ApprovedAtUtc = DateTimeOffset.UtcNow
            },
            cancellationToken);

        _pendingApprovals.TryRemove(token, out _);
        return new ApprovalDecision
        {
            IsApproved = true,
            RequiresConfirmation = false,
            Message = "Action approved and persisted."
        };
    }

    private string GetOrCreatePendingToken(long userId, ApprovalAction action)
    {
        RemoveExpiredPending();
        var existing = _pendingApprovals.Values.FirstOrDefault(value => value.UserId == userId && value.Action == action);
        if (existing is not null)
        {
            return existing.Token;
        }

        var token = Guid.NewGuid().ToString("N")[..8];
        _pendingApprovals[token] = new PendingApproval
        {
            Token = token,
            UserId = userId,
            Action = action,
            ExpiresAtUtc = DateTimeOffset.UtcNow.Add(_confirmTtl)
        };
        return token;
    }

    private void RemoveExpiredPending()
    {
        var nowUtc = DateTimeOffset.UtcNow;
        foreach (var item in _pendingApprovals)
        {
            if (item.Value.ExpiresAtUtc < nowUtc)
            {
                _pendingApprovals.TryRemove(item.Key, out _);
            }
        }
    }
}
