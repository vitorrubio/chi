using Vlr.Assistant.Application.Abstractions;
using Vlr.Assistant.Application.Agents;
using Vlr.Assistant.Application.Chat;
using Vlr.Assistant.Application.Configuration;
using Vlr.Assistant.Application.Policies;
using Vlr.Assistant.Application.Tools;
using Vlr.Assistant.Domain.Repositories;
using Vlr.Assistant.Infrastructure.DependencyInjection;
using Vlr.Assistant.Infrastructure.Persistence;
using Vlr.Assistant.Infrastructure.Telegram;
using Vlr.Assistant.Host;

var builder = Host.CreateApplicationBuilder(args);

builder.Configuration
    .AddJsonFile("appsettings.json", optional: true)
    .AddJsonFile("appsettings.Development.json", optional: true)
    .AddEnvironmentVariables();

var options = new AssistantOptions();
builder.Configuration.Bind(options);
options.TelegramBotToken = GetEnv("TELEGRAM_BOT_TOKEN", options.TelegramBotToken);
options.AllowedUserIds = GetEnv("ALLOWED_USER_IDS", options.AllowedUserIds);
options.RequirePassphrase = bool.TryParse(GetEnv("REQUIRE_PASSPHRASE", options.RequirePassphrase.ToString()), out var requirePassphrase)
    ? requirePassphrase
    : options.RequirePassphrase;
options.BotPassphrase = GetEnv("BOT_PASSPHRASE", options.BotPassphrase);
options.ConfirmTtlSeconds = int.TryParse(GetEnv("CONFIRM_TTL_SECONDS", options.ConfirmTtlSeconds.ToString()), out var confirmTtlSeconds)
    ? confirmTtlSeconds
    : options.ConfirmTtlSeconds;
options.AllowedProjectRoots = GetEnv("ALLOWED_PROJECT_ROOTS", options.AllowedProjectRoots);
options.ApprovalStorePath = GetEnv("APPROVAL_STORE_PATH", options.ApprovalStorePath);
options.DirmapOutput = GetEnv("DIRMAP_OUTPUT", options.DirmapOutput);
options.DirmapDepth = int.TryParse(GetEnv("DIRMAP_DEPTH", options.DirmapDepth.ToString()), out var dirmapDepth)
    ? dirmapDepth
    : options.DirmapDepth;
options.SpawnAgents = GetEnv("SPAWN_AGENTS", options.SpawnAgents);
builder.Services.AddSingleton(options);

builder.Services.AddSingleton<AuthorizationPolicy>();
builder.Services.AddSingleton<SandboxPolicy>();
builder.Services.AddSingleton<ToolProposalParser>();
builder.Services.AddSingleton<SubagentRequestValidator>();
builder.Services.AddSingleton<SubagentSessionManager>();
builder.Services.AddSingleton<ApprovalPolicy>();
builder.Services.AddSingleton<CommandDispatcher>();
builder.Services.AddSingleton<IApprovalRepository>(_ => new JsonApprovalRepository(options.ApprovalStorePath));
builder.Services.AddInfrastructure();
builder.Services.AddHttpClient<TelegramApiClient>();
builder.Services.AddHostedService<Worker>();
builder.Services.AddHostedService<TelegramPollingWorker>();

var host = builder.Build();
host.Run();

static string GetEnv(string key, string fallback)
{
    return Environment.GetEnvironmentVariable(key) ?? fallback;
}
