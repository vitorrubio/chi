namespace Vlr.Assistant.Application.Chat;

public sealed class MessageContext
{
    public long UserId { get; init; }
    public long ChatId { get; init; }
    public string Text { get; init; } = string.Empty;
}
