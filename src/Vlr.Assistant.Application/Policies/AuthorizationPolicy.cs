using Vlr.Assistant.Application.Configuration;

namespace Vlr.Assistant.Application.Policies;

public sealed class AuthorizationPolicy
{
    private readonly HashSet<long> _allowedUserIds;
    private readonly AssistantOptions _options;

    public AuthorizationPolicy(AssistantOptions options)
    {
        _options = options;
        _allowedUserIds = options.ParseAllowedUserIds().ToHashSet();
    }

    public AuthorizationResult Authorize(long userId, string? passphrase)
    {
        if (!_allowedUserIds.Contains(userId))
        {
            return new AuthorizationResult
            {
                IsAuthorized = false,
                Reason = "User is not allowlisted."
            };
        }

        if (!_options.RequirePassphrase)
        {
            return new AuthorizationResult
            {
                IsAuthorized = true,
                Reason = "Authorized."
            };
        }

        if (string.IsNullOrWhiteSpace(passphrase) || !string.Equals(passphrase, _options.BotPassphrase, StringComparison.Ordinal))
        {
            return new AuthorizationResult
            {
                IsAuthorized = false,
                Reason = "Invalid passphrase."
            };
        }

        return new AuthorizationResult
        {
            IsAuthorized = true,
            Reason = "Authorized."
        };
    }
}
