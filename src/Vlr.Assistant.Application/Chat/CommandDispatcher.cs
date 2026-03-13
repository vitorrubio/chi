using System.Text;
using Vlr.Assistant.Application.Agents;
using Vlr.Assistant.Application.Configuration;
using Vlr.Assistant.Application.Policies;
using Vlr.Assistant.Domain.Approvals;

namespace Vlr.Assistant.Application.Chat;

public sealed class CommandDispatcher
{
    private const string PinFlag = "--pin";
    private readonly AssistantOptions _options;
    private readonly AuthorizationPolicy _authorizationPolicy;
    private readonly ApprovalPolicy _approvalPolicy;
    private readonly SubagentRequestValidator _subagentRequestValidator;
    private readonly SubagentSessionManager _subagentSessionManager;

    public CommandDispatcher(
        AssistantOptions options,
        AuthorizationPolicy authorizationPolicy,
        ApprovalPolicy approvalPolicy,
        SubagentRequestValidator subagentRequestValidator,
        SubagentSessionManager subagentSessionManager)
    {
        _options = options;
        _authorizationPolicy = authorizationPolicy;
        _approvalPolicy = approvalPolicy;
        _subagentRequestValidator = subagentRequestValidator;
        _subagentSessionManager = subagentSessionManager;
    }

    public async Task<string> DispatchAsync(MessageContext context, CancellationToken cancellationToken)
    {
        var text = context.Text.Trim();
        if (!text.StartsWith('/'))
        {
            var routed = _subagentSessionManager.RouteUserReply(context.UserId, text);
            return routed.Routed
                ? $"[AGENT:{routed.Agent}] Received your reply and resumed session {routed.SessionId}."
                : "Chat mode is active. Command support is available with /help.";
        }

        var (sanitizedText, pin) = ExtractPin(text);
        var authorization = _authorizationPolicy.Authorize(context.UserId, pin);
        if (!authorization.IsAuthorized)
        {
            return $"Unauthorized: {authorization.Reason}";
        }

        var parts = sanitizedText.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var command = parts[0].ToLowerInvariant();
        var args = parts.Length > 1 ? parts[1] : string.Empty;

        return command switch
        {
            "/help" => BuildHelp(),
            "/status" => BuildStatus(),
            "/confirm" => await ConfirmAsync(context.UserId, args, cancellationToken),
            "/spawn" => Spawn(context.UserId, args),
            _ => "Unknown command. Use /help."
        };
    }

    private string BuildHelp()
    {
        return """
               CHI commands:
               /help --pin <passphrase>
               /status --pin <passphrase>
               /confirm <token> --pin <passphrase>
               /spawn <agent> --prompt "<text>" [--mode text_only|text_and_patch_only] --pin <passphrase>
               """;
    }

    private string BuildStatus()
    {
        var roots = _options.ParseAllowedRoots();
        var sb = new StringBuilder();
        sb.AppendLine("CHI status: running");
        sb.AppendLine($"Allowed roots: {roots.Count}");
        foreach (var root in roots)
        {
            sb.AppendLine($"- {root}");
        }

        sb.AppendLine($"Spawn agents: {string.Join(", ", _options.ParseSpawnAgents().OrderBy(value => value))}");
        sb.AppendLine($"Approval TTL seconds: {_options.ConfirmTtlSeconds}");
        return sb.ToString();
    }

    private async Task<string> ConfirmAsync(long userId, string args, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(args))
        {
            return "Usage: /confirm <token> --pin <passphrase>";
        }

        var token = args.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).FirstOrDefault();
        if (string.IsNullOrWhiteSpace(token))
        {
            return "Usage: /confirm <token> --pin <passphrase>";
        }

        var result = await _approvalPolicy.ConfirmAsync(userId, token, cancellationToken);
        return result.Message;
    }

    private string Spawn(long userId, string args)
    {
        if (string.IsNullOrWhiteSpace(args))
        {
            return "Usage: /spawn <agent> --prompt \"<text>\" [--mode text_only|text_and_patch_only] --pin <passphrase>";
        }

        var tokens = TokenizeArgs(args);
        if (tokens.Count == 0)
        {
            return "Invalid spawn command.";
        }

        var agent = tokens[0].ToLowerInvariant();
        var prompt = ReadOption(tokens, "--prompt");
        var mode = ReadOption(tokens, "--mode") ?? "text_and_patch_only";
        if (string.IsNullOrWhiteSpace(prompt))
        {
            return "Spawn requires --prompt.";
        }

        var validation = _subagentRequestValidator.Validate(agent, mode);
        if (!validation.IsValid)
        {
            return $"Spawn rejected: {validation.Error}";
        }

        var session = _subagentSessionManager.Start(userId, agent);
        _subagentSessionManager.SetWaitingForInput(session.SessionId, "Initial prompt accepted.");
        return $"Spawn accepted for {agent}. Session: {session.SessionId}. Prompt length: {prompt.Length}.";
    }

    public async Task<string> RequestApprovalAsync(long userId, ApprovalAction action, bool isGitRepository, CancellationToken cancellationToken)
    {
        var result = await _approvalPolicy.EvaluateAsync(userId, action, isGitRepository, cancellationToken);
        return result.Message;
    }

    private static (string SanitizedText, string? Pin) ExtractPin(string text)
    {
        var markerIndex = text.IndexOf(PinFlag, StringComparison.OrdinalIgnoreCase);
        if (markerIndex < 0)
        {
            return (text, null);
        }

        var left = text[..markerIndex].TrimEnd();
        var right = text[(markerIndex + PinFlag.Length)..].TrimStart();
        var pin = right.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).FirstOrDefault();
        return (left, pin);
    }

    private static List<string> TokenizeArgs(string value)
    {
        var result = new List<string>();
        var sb = new StringBuilder();
        var inQuotes = false;

        foreach (var ch in value)
        {
            if (ch == '"')
            {
                inQuotes = !inQuotes;
                continue;
            }

            if (!inQuotes && char.IsWhiteSpace(ch))
            {
                if (sb.Length > 0)
                {
                    result.Add(sb.ToString());
                    sb.Clear();
                }
                continue;
            }

            sb.Append(ch);
        }

        if (sb.Length > 0)
        {
            result.Add(sb.ToString());
        }

        return result;
    }

    private static string? ReadOption(IReadOnlyList<string> tokens, string optionName)
    {
        for (var i = 0; i < tokens.Count - 1; i++)
        {
            if (string.Equals(tokens[i], optionName, StringComparison.OrdinalIgnoreCase))
            {
                return tokens[i + 1];
            }
        }

        return null;
    }
}
