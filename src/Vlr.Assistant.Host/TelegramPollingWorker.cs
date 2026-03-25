using Vlr.Assistant.Application.Chat;
using Vlr.Assistant.Application.Configuration;
using Vlr.Assistant.Infrastructure.Telegram;

namespace Vlr.Assistant.Host;

public sealed class TelegramPollingWorker : BackgroundService
{
    private readonly ILogger<TelegramPollingWorker> _logger;
    private readonly AssistantOptions _options;
    private readonly TelegramApiClient _telegramApiClient;
    private readonly CommandDispatcher _commandDispatcher;

    public TelegramPollingWorker(
        ILogger<TelegramPollingWorker> logger,
        AssistantOptions options,
        TelegramApiClient telegramApiClient,
        CommandDispatcher commandDispatcher)
    {
        _logger = logger;
        _options = options;
        _telegramApiClient = telegramApiClient;
        _commandDispatcher = commandDispatcher;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (string.IsNullOrWhiteSpace(_options.TelegramBotToken))
        {
            _logger.LogWarning("TELEGRAM_BOT_TOKEN is empty. Telegram polling worker will stay idle.");
            return;
        }

        long? offset = null;
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var updates = await _telegramApiClient.GetUpdatesAsync(offset, stoppingToken);
                foreach (var update in updates.OrderBy(item => item.UpdateId))
                {
                    offset = update.UpdateId + 1;
                    var message = update.Message;
                    if (message?.From is null || string.IsNullOrWhiteSpace(message.Text))
                    {
                        continue;
                    }

                    var response = await _commandDispatcher.DispatchAsync(
                        new MessageContext
                        {
                            UserId = message.From.Id,
                            ChatId = message.Chat.Id,
                            Text = message.Text
                        },
                        stoppingToken);

                    await _telegramApiClient.SendMessageAsync(message.Chat.Id, response, stoppingToken);
                }
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Telegram polling loop failed. Retrying.");
                await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
            }
        }
    }
}
