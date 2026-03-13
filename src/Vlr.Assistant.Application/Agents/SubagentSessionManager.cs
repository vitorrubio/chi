using System.Collections.Concurrent;

namespace Vlr.Assistant.Application.Agents;

public sealed class SubagentSessionManager
{
    private readonly ConcurrentDictionary<Guid, AgentSession> _sessions = new();

    public AgentSession Start(long userId, string agent)
    {
        var session = new AgentSession
        {
            SessionId = Guid.NewGuid(),
            UserId = userId,
            Agent = agent,
            IsWaitingUserInput = false,
            UpdatedAtUtc = DateTimeOffset.UtcNow
        };
        _sessions[session.SessionId] = session;
        return session;
    }

    public bool SetWaitingForInput(Guid sessionId, string question)
    {
        if (!_sessions.TryGetValue(sessionId, out var session))
        {
            return false;
        }

        session.IsWaitingUserInput = true;
        session.PendingQuestion = question;
        session.UpdatedAtUtc = DateTimeOffset.UtcNow;
        return true;
    }

    public RouteInputResult RouteUserReply(long userId, string message)
    {
        var session = _sessions.Values
            .Where(item => item.UserId == userId && item.IsWaitingUserInput)
            .OrderByDescending(item => item.UpdatedAtUtc)
            .FirstOrDefault();

        if (session is null)
        {
            return new RouteInputResult { Routed = false };
        }

        session.IsWaitingUserInput = false;
        session.PendingQuestion = string.Empty;
        session.UpdatedAtUtc = DateTimeOffset.UtcNow;
        return new RouteInputResult
        {
            Routed = true,
            SessionId = session.SessionId,
            Agent = session.Agent,
            Input = message
        };
    }
}
