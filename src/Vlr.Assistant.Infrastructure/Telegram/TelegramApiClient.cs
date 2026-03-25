using System.Text;
using System.Text.Json;
using Vlr.Assistant.Application.Configuration;

namespace Vlr.Assistant.Infrastructure.Telegram;

public sealed class TelegramApiClient
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;

    public TelegramApiClient(HttpClient httpClient, AssistantOptions options)
    {
        _httpClient = httpClient;
        _baseUrl = $"https://api.telegram.org/bot{options.TelegramBotToken}/";
    }

    public async Task<IReadOnlyList<TelegramUpdate>> GetUpdatesAsync(long? offset, CancellationToken cancellationToken)
    {
        var url = $"{_baseUrl}getUpdates?timeout=25";
        if (offset.HasValue)
        {
            url += $"&offset={offset.Value}";
        }

        using var response = await _httpClient.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();

        await using var responseStream = await response.Content.ReadAsStreamAsync(cancellationToken);
        var payload = await JsonSerializer.DeserializeAsync<TelegramGetUpdatesResponse>(responseStream, cancellationToken: cancellationToken);
        if (payload is null || !payload.Ok)
        {
            return [];
        }

        return payload.Result;
    }

    public async Task SendMessageAsync(long chatId, string text, CancellationToken cancellationToken)
    {
        var payload = JsonSerializer.Serialize(new
        {
            chat_id = chatId,
            text
        });

        using var content = new StringContent(payload, Encoding.UTF8, "application/json");
        using var response = await _httpClient.PostAsync($"{_baseUrl}sendMessage", content, cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}
