using Vlr.Assistant.Application.Configuration;
using Vlr.Assistant.Application.Policies;
using Vlr.Assistant.Domain.Approvals;
using Vlr.Assistant.UnitTests.TestDoubles;

namespace Vlr.Assistant.UnitTests;

public sealed class ApprovalPolicyTests
{
    [Fact]
    public async Task Evaluate_ShouldRequireApprovalOnFirstUse_ThenPersistAfterConfirm()
    {
        var repository = new InMemoryApprovalRepository();
        var options = new AssistantOptions { ConfirmTtlSeconds = 60 };
        var sut = new ApprovalPolicy(repository, options);

        var initial = await sut.EvaluateAsync(8110348439, ApprovalAction.OverwriteFile, isGitRepository: false, CancellationToken.None);
        Assert.False(initial.IsApproved);
        Assert.True(initial.RequiresConfirmation);
        Assert.False(string.IsNullOrWhiteSpace(initial.ConfirmToken));

        var confirmed = await sut.ConfirmAsync(8110348439, initial.ConfirmToken!, CancellationToken.None);
        Assert.True(confirmed.IsApproved);

        var afterConfirm = await sut.EvaluateAsync(8110348439, ApprovalAction.OverwriteFile, isGitRepository: false, CancellationToken.None);
        Assert.True(afterConfirm.IsApproved);
        Assert.False(afterConfirm.RequiresConfirmation);
    }
}
