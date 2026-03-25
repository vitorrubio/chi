using Vlr.Assistant.Application.Configuration;
using Vlr.Assistant.Application.Policies;

namespace Vlr.Assistant.UnitTests;

public sealed class AuthorizationPolicyTests
{
    [Fact]
    public void Authorize_ShouldDenyUserOutsideAllowlist()
    {
        var options = new AssistantOptions
        {
            AllowedUserIds = "1;2;3",
            RequirePassphrase = false
        };
        var sut = new AuthorizationPolicy(options);

        var result = sut.Authorize(99, null);

        Assert.False(result.IsAuthorized);
        Assert.Contains("allowlisted", result.Reason, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Authorize_ShouldRequirePassphraseWhenEnabled()
    {
        var options = new AssistantOptions
        {
            AllowedUserIds = "8110348439",
            RequirePassphrase = true,
            BotPassphrase = "123456"
        };
        var sut = new AuthorizationPolicy(options);

        var result = sut.Authorize(8110348439, "000000");

        Assert.False(result.IsAuthorized);
        Assert.Contains("passphrase", result.Reason, StringComparison.OrdinalIgnoreCase);
    }
}
