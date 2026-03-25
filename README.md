# CHI

![CHI Mascot](assets/chi.png)

## Name, Overview, And Project Goal
CHI is a private, containerized Telegram AI assistant focused on secure project automation for a single authorized user.

Key goals:
- chat-first assistant behavior for normal (non-slash) messages;
- strict allowlist + passphrase enforcement;
- sandboxed file/process actions restricted to configured roots;
- approval-gated state-changing operations with confirmation tokens;
- startup generation of a directory map from allowed mounted roots.

Architecture:
- `Domain`
- `Application`
- `Infrastructure`
- `Host`
- `UnitTests`

## Clone, Configure, Run, And Debug Locally

Prerequisites:
- Docker on WSL2
- Telegram bot token (`@BotFather`)
- Telegram numeric user id (`@userinfobot`)
- Optional local SDK: `.NET 10`

Clone:
```bash
git clone https://github.com/<your-org>/chi.git
cd chi
```

Create `.env` from template:
```bash
cp .env_copy-me .env
```

Edit `.env` (example):
```dotenv
TELEGRAM_BOT_TOKEN=1234567890:your_real_token_here
ALLOWED_USER_IDS=8110348439
REQUIRE_PASSPHRASE=true
BOT_PASSPHRASE=123456
ALLOWED_PROJECT_ROOTS=/mnt/projects/chi
```

Run with Docker Compose:
```bash
docker compose build
docker compose up -d
docker compose logs -f chi
```

Native debug run:
```bash
dotnet restore Chi.sln
dotnet run --project src/Vlr.Assistant.Host/Vlr.Assistant.Host.csproj
```

Run tests:
```bash
dotnet test Chi.sln -v minimal
```

Important files:
- `.env` contains secrets and must stay local only.
- `.env_copy-me` mirrors `.env` with obfuscated secrets.
- `docs/allowed-roots-map.md` is generated at startup.
- `data/approvals.json` stores remembered approvals.

## Changelog (Descending)
### 2026-03-13
- Added Telegram polling command flow for `/help`, `/status`, `/confirm`, and `/spawn`.
- Added command-level passphrase support via `--pin`.
- Validated tests with `.NET SDK 10.0.201`.
- Improved repository hygiene with expanded `.gitignore` and `.editorconfig`.
- Updated setup documentation with mascot illustration and runnable examples.

### 2026-03-12
- Bootstrapped the layered .NET 10 solution and initial secure policies.
- Added approval persistence, sandbox checks, tool validation, and subagent session routing.
- Added Docker, compose, env templates, and base unit test suite.
