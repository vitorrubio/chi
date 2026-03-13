using Vlr.Assistant.Application.Configuration;
using Vlr.Assistant.Application.Policies;

namespace Vlr.Assistant.UnitTests;

public sealed class SandboxPolicyTests
{
    [Fact]
    public void EnsureAllowed_ShouldRejectTraversalEscape()
    {
        var root = Path.GetFullPath(Path.Combine(Path.GetTempPath(), "chi-sandbox-root"));
        var options = new AssistantOptions { AllowedProjectRoots = root };
        var sut = new SandboxPolicy(options);
        var candidate = Path.Combine(root, "..", "outside.txt");

        var result = sut.EnsureAllowed(candidate);

        Assert.False(result.IsAllowed);
    }

    [Fact]
    public void EnsureAllowed_ShouldAcceptPathInsideRoot()
    {
        var root = Path.GetFullPath(Path.Combine(Path.GetTempPath(), "chi-sandbox-root"));
        var options = new AssistantOptions { AllowedProjectRoots = root };
        var sut = new SandboxPolicy(options);
        var candidate = Path.Combine(root, "nested", "file.txt");

        var result = sut.EnsureAllowed(candidate);

        Assert.True(result.IsAllowed);
    }
}
