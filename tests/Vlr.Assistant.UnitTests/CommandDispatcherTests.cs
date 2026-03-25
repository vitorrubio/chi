using Vlr.Assistant.Application.Agents;
using Vlr.Assistant.Application.Chat;
using Vlr.Assistant.Application.Configuration;
using Vlr.Assistant.Application.Policies;
using Vlr.Assistant.Domain.Approvals;
using Vlr.Assistant.UnitTests.TestDoubles;

namespace Vlr.Assistant.UnitTests;

public sealed class CommandDispatcherTests
{
    [Fact]
    public async Task DispatchAsync_ShouldReturnHelpForAuthorizedUser()
    {
        var dispatcher = BuildDispatcher();

        var result = await dispatcher.DispatchAsync(
            new MessageContext { UserId = 8110348439, ChatId = 1, Text = "/help --pin 123456" },
            CancellationToken.None);

        Assert.Contains("CHI commands", result, StringComparison.Ordinal);
    }

    [Fact]
    public async Task DispatchAsync_ShouldRejectSpawnWithUnknownAgent()
    {
        var dispatcher = BuildDispatcher();

        var result = await dispatcher.DispatchAsync(
            new MessageContext { UserId = 8110348439, ChatId = 1, Text = "/spawn unknown --prompt \"x\" --mode text_only --pin 123456" },
            CancellationToken.None);

        Assert.Contains("Spawn rejected", result, StringComparison.Ordinal);
    }

    [Fact]
    public async Task DispatchAsync_ShouldConfirmPendingApproval()
    {
        var repository = new InMemoryApprovalRepository();
        var options = BuildOptions();
        var approvalPolicy = new ApprovalPolicy(repository, options);
        var dispatcher = new CommandDispatcher(
            options,
            new AuthorizationPolicy(options),
            approvalPolicy,
            new SubagentRequestValidator(options),
            new SubagentSessionManager());

        var pending = await approvalPolicy.EvaluateAsync(8110348439, ApprovalAction.DeleteFile, isGitRepository: true, CancellationToken.None);
        var command = $"/confirm {pending.ConfirmToken} --pin 123456";

        var result = await dispatcher.DispatchAsync(
            new MessageContext { UserId = 8110348439, ChatId = 1, Text = command },
            CancellationToken.None);

        Assert.Contains("approved", result, StringComparison.OrdinalIgnoreCase);
    }

    private static CommandDispatcher BuildDispatcher()
    {
        var options = BuildOptions();
        return new CommandDispatcher(
            options,
            new AuthorizationPolicy(options),
            new ApprovalPolicy(new InMemoryApprovalRepository(), options),
            new SubagentRequestValidator(options),
            new SubagentSessionManager());
    }

    private static AssistantOptions BuildOptions()
    {
        return new AssistantOptions
        {
            AllowedUserIds = "8110348439",
            RequirePassphrase = true,
            BotPassphrase = "123456",
            AllowedProjectRoots = "/mnt/projects/chi",
            SpawnAgents = "claude,codex,gemini,groq,opencode,manus"
        };
    }
}
