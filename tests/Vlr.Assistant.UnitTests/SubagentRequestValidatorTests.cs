using Vlr.Assistant.Application.Agents;
using Vlr.Assistant.Application.Configuration;

namespace Vlr.Assistant.UnitTests;

public sealed class SubagentRequestValidatorTests
{
    [Fact]
    public void Validate_ShouldRejectUnknownAgent()
    {
        var options = new AssistantOptions { SpawnAgents = "codex,gemini,opencode" };
        var sut = new SubagentRequestValidator(options);

        var result = sut.Validate("manus", "text_and_patch_only");

        Assert.False(result.IsValid);
    }

    [Fact]
    public void Validate_ShouldAcceptKnownAgentAndMode()
    {
        var options = new AssistantOptions { SpawnAgents = "claude,codex,gemini,groq,opencode,manus" };
        var sut = new SubagentRequestValidator(options);

        var result = sut.Validate("manus", "text_and_patch_only");

        Assert.True(result.IsValid);
    }
}
