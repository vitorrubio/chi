# CHI

## Project Overview And Goal
CHI is a private Telegram AI assistant designed for secure software operations inside explicitly allowed project directories. The solution follows a layered architecture (Domain, Application, Infrastructure, Host) and is container-first for WSL/Linux, with Windows console execution for local testing.

Primary goals:
- Chat-first Telegram assistant behavior for non-slash messages.
- Strict user allowlist and passphrase enforcement.
- Approval-gated state-changing actions with persistent remembered approvals.
- Safe sandbox path checks against allowed roots.
- Startup generation of a Markdown directory map from mounted allowed roots.
- Subagent execution model prepared for `claude`, `codex`, `gemini`, `groq`, `opencode`, and `manus`.

Bot identity defaults:
- Name: `CHI`
- Avatar source: [assets/chi.png](E:\source\repos\_github\chi\assets\chi.png)

## Local Setup, Build, Run, And Debug Commands

Prerequisites:
- Docker engine on WSL2.
- `.NET SDK 10` for native local run (current workspace may still have older SDK).
- Telegram bot token from BotFather.
- Your Telegram numeric user id.

Telegram setup:
1. Open Telegram and chat with `@BotFather`.
2. Run `/newbot`, choose display name `CHI`, and pick a username ending with `bot`.
3. Save the generated token.
4. Optional avatar: send `/setuserpic`, choose your bot, upload [assets/chi.png](E:\source\repos\_github\chi\assets\chi.png).
5. Open `@userinfobot` and send a message to get your numeric Telegram user id.

Environment setup:
1. Copy `.env_copy-me` to `.env`.
2. Fill at least:
   - `TELEGRAM_BOT_TOKEN`
   - `ALLOWED_USER_IDS`
   - `BOT_PASSPHRASE`
   - `ALLOWED_PROJECT_ROOTS`
3. Never commit `.env`.

Important:
- If a token is ever exposed in chat/logs, rotate immediately in BotFather (`/revoke` then `/token`).

Build and run with Docker Compose:
```bash
docker compose build
docker compose up -d
docker compose logs -f chi
```

Native run for local debugging:
```bash
dotnet restore Chi.sln
dotnet run --project src/Vlr.Assistant.Host/Vlr.Assistant.Host.csproj
```

Tests:
```bash
dotnet test Chi.sln
```

Key generated/runtime files:
- `.env_copy-me`: configuration template
- `appsettings.example.json`: non-secret settings reference
- `docs/allowed-roots-map.md`: generated startup directory map
- `data/approvals.json`: persisted remembered approvals
- `data/tasks.json`: task runner config placeholder

Security model summary:
- User allowlist by Telegram numeric id.
- Optional required passphrase.
- Sandbox restriction to `ALLOWED_PROJECT_ROOTS`.
- No generic arbitrary shell command endpoint.
- Approval + confirmation token for state-changing actions.
- Persistent approval grants by user/action.

## Changelog (Descending)

### 2026-03-13
- Installed and validated local `.NET SDK 10.0.201` for development/testing.
- Added Telegram long polling integration with secure command dispatch.
- Implemented command handlers:
  - `/help`
  - `/status`
  - `/confirm <token>`
  - `/spawn <agent> --prompt "<text>" [--mode ...]`
- Added command-level passphrase support via `--pin`.
- Added unit tests for `CommandDispatcher` command flow and approval confirmation path.

### 2026-03-12
- Bootstrapped layered .NET solution (`Domain`, `Application`, `Infrastructure`, `Host`, `UnitTests`).
- Added base policies and validation logic:
  - authorization (allowlist + passphrase),
  - sandbox path restriction,
  - approval workflow with confirmation tokens and persistent grants,
  - tool proposal JSON parsing/whitelisting,
  - subagent spawn validation,
  - subagent turn-based input routing.
- Added infrastructure components:
  - JSON approval repository,
  - startup directory map generator.
- Added required delivery artifacts:
  - `.gitignore`,
  - `.env_copy-me`,
  - `appsettings.example.json`,
  - `Dockerfile`,
  - `docker-compose.yml`,
  - `data/tasks.json`.
- Added unit tests covering required policy/session/parser scenarios.
