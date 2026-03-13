using Vlr.Assistant.Application.Agents;

namespace Vlr.Assistant.UnitTests;

public sealed class SubagentSessionManagerTests
{
    [Fact]
    public void RouteUserReply_ShouldRouteToWaitingSession()
    {
        var sut = new SubagentSessionManager();
        var session = sut.Start(8110348439, "codex");
        sut.SetWaitingForInput(session.SessionId, "Need clarification?");

        var result = sut.RouteUserReply(8110348439, "Use option A.");

        Assert.True(result.Routed);
        Assert.Equal(session.SessionId, result.SessionId);
        Assert.Equal("codex", result.Agent);
        Assert.Equal("Use option A.", result.Input);
    }

    [Fact]
    public void RouteUserReply_ShouldNotRouteWhenNoWaitingSession()
    {
        var sut = new SubagentSessionManager();

        var result = sut.RouteUserReply(8110348439, "hello");

        Assert.False(result.Routed);
    }
}
