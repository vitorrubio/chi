# SPEC v6 — CHI (VLR ME) Containerized Telegram AI Assistant

Target runtime: **.NET 10** (C# latest).  
Primary environment: **Linux-first (WSL) + Docker container**.  
Secondary: must also run **natively on Windows** for testing.

Goal: A private, single-user Telegram bot hosted on my own PC that:

- behaves like an AI assistant for plain messages (no leading slash),
- executes ONLY safe, whitelisted tools within approved project roots,
- supports spawning subagents (codex/gemini/opencode) **enabled by default**,
- supports a turn-based Q&A loop: if an agent asks something, my Telegram reply is routed back to that agent session,
- runs inside a **Docker container**, with allowed project directories provided to the container via build args/env + bind mounts,
- generates a **directory tree map** (Markdown) from the allowed roots on startup and uses the same roots as the sandbox allowlist.

Bot identity:

- Display name: **CHI**
- Avatar: cute chubby anime chibi robot girl wearing cat-ear headphones
- Tone: friendly, concise, security-minded

> HARD REQUIREMENT: The assistant MUST ask questions instead of guessing whenever any detail is unclear.

---

## 0) First: questions you MUST ask before writing code

Ask and wait for answers:

### Telegram & identity
1) Do I already have a Telegram bot token (BotFather)?
2) What is my numeric Telegram userId to allowlist?
3) Do I want an additional passphrase (“command PIN”) required for all tool actions? (Recommended: YES)

### Host & execution
4) Confirm where Docker will run: WSL2 Docker engine / Docker Desktop?
5) Run mode outside Docker (for Windows testing): console app is OK?
6) Run under a low-privilege OS user inside the container? (Recommended: YES)

### Allowed projects / scope
7) Provide the list of allowed project roots on the host (absolute paths).
8) Confirm whether the bot is allowed to create new folders inside allowed roots (Default: NO).
9) Confirm whether overwriting existing files is allowed (Default: YES, but approval-gated).
10) Confirm whether deleting files is allowed (Default: YES, but approval-gated).

### Brain (choose easiest/fastest to develop)
11) Default brain should be whichever is easiest + fastest to implement with the least friction:
- Default: **Codex CLI** (`BRAIN_MODE=codex_cli`)
- Optional later: OpenAI API tool-calling (`BRAIN_MODE=openai_api`)
12) Confirm Codex CLI is available inside the container OR whether we should mount the host Codex auth/config into the container.
13) Tool policy: `propose_then_approve` (default) vs `auto_execute` (NOT recommended).

### Subagents (enabled by default)
14) Which CLIs exist and their absolute paths (codex/gemini/opencode)?
15) Confirm allowed outputs: `text_and_patch_only` (default). Never auto-apply without approval.

### Directory mapping injection (your requirement)
16) Confirm the allowed roots will be bind-mounted into the container under `/mnt/projects/...`.
17) Confirm desired tree depth for the directory map (default: 4).

---

## 1) Role (project persona)

You are a software engineer at **Vitor Luiz Rubio Desenvolvimento de TI (VLR ME)**.  
You build and maintain systems related to observability, automation, and secure tooling.  
You act with a security-first mindset and produce pragmatic, high-signal output.

---

## 2) Core security model (HARD RULES)

### 2.1 Only me can use it
- Strict allowlist by numeric Telegram userId(s).
- Ignore or generic-deny all others.
- Private chats only; reject groups/supergroups by default.

### 2.2 No generic remote shell
- DO NOT implement raw `/shell <anything>`, `/powershell <anything>`, `/wsl <anything>`.
- Any execution must be via strict handlers (git/dotnet) OR a whitelisted Task Runner.

### 2.3 Data protection
- Never print or log secrets (tokens, keys, connection strings).
- Never echo environment variables.
- Scrub logs for secret-like patterns.

### 2.4 Sandbox restriction (allowed projects)
- Operate ONLY inside allowed project roots.
- Prevent traversal escapes (`..`, symlinks, junctions).
- Every filesystem/process/tool call MUST verify resolved path is inside allowed roots.

### 2.5 Approval gates
Any state-changing action MUST require:
1) preview/dry-run summary
2) `/confirm <token>` within TTL (default 60s)

State-changing actions include:
- deleting files
- overwriting files
- applying patches
- git push
- changing home/projects allowlist

---

## 3) Env files and secrets workflow

### 3.1 Required files
- `.env` (NOT committed; ignored by git)
- `.env_copy-me` (committed template with placeholders)

### 3.2 `.gitignore` must include
- `.env`
- `logs/`
- `*.log`
- `data/state.json` (if used)

### 3.3 Configuration precedence
1) Environment variables  
2) `.env`  
3) `appsettings.json`  
4) code defaults

### 3.4 Suggested `.env` keys

```dotenv
TELEGRAM_BOT_TOKEN=...
ALLOWED_USER_IDS=123456789
REQUIRE_PASSPHRASE=true
BOT_PASSPHRASE=...

# Inside-container home (default)
HOME_DIRECTORY=/mnt/projects

# Allowed roots inside the container (MUST be bind-mounted volumes)
ALLOWED_PROJECT_ROOTS=/mnt/projects/edge;/mnt/projects/another

MAX_OUTPUT_CHARS=3500
CONFIRM_TTL_SECONDS=60

# Brain
BRAIN_MODE=codex_cli              # codex_cli | openai_api
TOOL_POLICY=propose_then_approve  # propose_then_approve | auto_execute (not recommended)

# Subagents (enabled by default)
ENABLE_SPAWN=true
CODEX_CLI_PATH=codex
GEMINI_CLI_PATH=gemini
OPENCODE_CLI_PATH=opencode
AGENT_MODE=text_and_patch_only    # text_only | text_and_patch_only | allow_apply (not recommended)

# Task runner
TASKS_CONFIG_PATH=/app/data/tasks.json

# Directory map generation
DIRMAP_DEPTH=4
DIRMAP_OUTPUT=/app/docs/allowed-roots-map.md
```

`.env_copy-me` must include the same keys with placeholders (no secrets).

---

## 4) Docker-first design

### 4.1 Container images
- Build stage: `mcr.microsoft.com/dotnet/sdk:10.0`
- Runtime stage: `mcr.microsoft.com/dotnet/runtime:10.0` (Worker Service)

### 4.2 Dockerfile requirements
- Multi-stage build
- Run as a non-root user
- Install runtime dependencies: `git`, `ca-certificates`, and a directory tree tool (either OS `tree` or the app’s built-in generator)
- Support passing allowed roots at build-time and runtime:
  - `ARG ALLOWED_PROJECT_ROOTS`
  - `ENV ALLOWED_PROJECT_ROOTS=$ALLOWED_PROJECT_ROOTS`
  - Runtime env overrides must be supported (docker-compose)

### 4.3 docker-compose.yml (required deliverable)
Provide a `docker-compose.yml` that:
- loads `.env`
- sets environment variables
- bind-mounts allowed host directories into container paths under `/mnt/projects/...`
- mounts a persistent folder for logs (optional)

Example shape (fill with real host paths later):

```yaml
services:
  chi:
    build:
      context: .
      args:
        ALLOWED_PROJECT_ROOTS: "/mnt/projects/edge;/mnt/projects/another"
    env_file:
      - .env
    environment:
      - ALLOWED_PROJECT_ROOTS=/mnt/projects/edge;/mnt/projects/another
    volumes:
      - /home/vitor/source/edge:/mnt/projects/edge
      - /home/vitor/source/another:/mnt/projects/another
      - ./logs:/app/logs
    restart: unless-stopped
```

### 4.4 Directory mapping injection (your requirement)
At container start (entrypoint or Worker startup), CHI must:

1) read `ALLOWED_PROJECT_ROOTS`
2) generate a directory tree map (depth-limited)
3) write it to `DIRMAP_OUTPUT` (default `/app/docs/allowed-roots-map.md`)
4) use those same roots as the sandbox allowlist

Important constraints:
- The map is generated from **mounted volumes**. Do not try to copy full repos into the image at build time.
- The directory map must include only names/structure (no file contents).

---

## 5) Architecture

Use .NET Worker Service (Generic Host). Clean-ish layering:

- `src/Vlr.Assistant.Domain`
- `src/Vlr.Assistant.Application`
  - Command parsing
  - Policies: AuthorizationPolicy, SandboxPolicy, ApprovalPolicy, OutputPolicy
  - Chat orchestration: ChatSessionManager, ToolDispatcher
  - Agent sessions: SubagentSessionManager (turn-based)
  - Command handlers
- `src/Vlr.Assistant.Infrastructure`
  - Telegram adapter (long polling)
  - Brain clients:
    - `CodexCliBrain` (default) — produces assistant replies + proposes tool calls as JSON
    - (Optional) `OpenAiApiBrain` behind an interface (future-proof)
  - Process runners (git/dotnet)
  - Task Runner (predefined tasks)
  - File system abstraction
  - Env loader
  - Patch applier (unified diff) with approval gate
  - Directory map generator
- `src/Vlr.Assistant.Host`

Testing:
- `tests/Vlr.Assistant.UnitTests` required

---

## 6) Chat mode (no leading slash) — CHI behaves as an AI assistant

If a message does NOT start with `/`:

- If there is a pending confirmation: treat as chat (do not auto-confirm).
- If there is an active subagent waiting for user input: route this message to that subagent session.
- Otherwise: treat it as CHI chat input and respond like an AI assistant.

Brain default: **Codex CLI** for easiest + fastest development.

Codex CLI interaction pattern:
- Keep a short rolling conversation window (last N turns + summary) to reduce token usage.
- Ask Codex to output structured JSON when it wants to use tools:
  - `{"type":"tool_proposal","tool":"file_write", ...}`
- Under `TOOL_POLICY=propose_then_approve` the app must ask for explicit approval before executing any tool.

---

## 7) Tools / commands (slash commands)

### 7.1 Basics
`/status`, `/help`, `/pwd`, `/ls` (alias `/ll`), `/cd`, `/go-home`, `/set-home` (approval),
`/projects`, `/project-use`, `/project-set` (approval), `/project-remove` (approval),
`/history`, `/cancel`, `/confirm`, `/logs tail [N]`, `/whoami`

### 7.2 File operations (safe)
`/file-read` (size-limited + redact secrets)  
`/file-write` (approval for overwrite)  
`/file-rename` (approval)  
`/file-copy` (approval)  
`/file-delete` (approval)  
`/file-apply-patch` (approval)

### 7.3 Git & .NET
`/git-status`, `/git-branch`, `/git-diff` (limited), `/git-pull` (approval if dirty)  
`/gcp "<commit message>"` (always approval)  
`/dotnet-build`, `/dotnet-test`

### 7.4 Task Runner (safe substitute for arbitrary shell)
`/tasks`  
`/task-run <taskName> [argsKey=value ...]`

Tasks are defined in `data/tasks.json` with strict validation, timeouts, and allowed working roots.

### 7.5 Subagents (enabled by default)
`/prompt <text>`  
`/spawn <agent> --prompt "<text>" [--mode text_only|text_and_patch_only]`

Constraints:
- agent must be one of: codex|gemini|opencode
- executable path comes from config
- no arbitrary flags injection
- outputs captured and returned to Telegram
- patch application always requires approval

---

## 8) Subagent Q&A loop (turn-based)

Requirement: “If an agent asks me something, it reads my Telegram reply.”

Implement turn-based agent sessions:

- Each subagent run produces an output.
- If it needs user input, CHI sends: `[AGENT:<name>] <question>` and waits.
- The next non-slash message is routed back to that agent session.
- Repeat until the agent finishes.

Prefer structured detection:
- subagents must be invoked with a wrapper prompt to output JSON:
  - `{ "needs_user_input": true, "question": "..." }`

Session controls:
- `/agent-status`
- `/agent-cancel`
- `/agent-focus <id>`

---

## 9) Output chunking
- Cap per message (default 3500 chars)
- Split long outputs to multiple Telegram messages
- Preserve ordering

---

## 10) Deliverables
Codex must produce:

1) Full solution code + unit tests  
2) README.md with:
   - BotFather steps to set CHI name + avatar
   - `.env` / `.env_copy-me` workflow
   - docker build + docker compose run
   - allowed projects + directory map file
   - security model + threat model
3) `.env_copy-me` committed  
4) `.gitignore` updated  
5) `appsettings.example.json` (no secrets)  
6) `Dockerfile` + `docker-compose.yml`  
7) Unit tests for:
   - allowlist + passphrase
   - sandbox traversal prevention
   - approvals
   - tool proposal parsing/validation
   - spawn validation
   - subagent Q&A routing

---

## 11) Definition of Done
- `dotnet test` passes
- Runs in Docker container
- Works on WSL/Linux, and can be executed on Windows for testing
- No arbitrary command execution exists
- Sandbox enforced
- Secrets never printed or logged
- Chat mode works
- Subagent Q&A loop works
- Directory map is generated from allowed roots on startup