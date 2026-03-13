namespace Vlr.Assistant.Application.Policies;

public sealed class AuthorizationResult
{
    public bool IsAuthorized { get; init; }
    public string Reason { get; init; } = string.Empty;
}
