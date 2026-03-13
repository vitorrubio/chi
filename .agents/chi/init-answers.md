# CHI - Init Answers (2026-03-12)

## User responses

1. Telegram bot token: provided by user (stored only as masked reference in docs).
2. Telegram user identity: numeric userId provided: `8110348439`.
   - Extra identifiers shared: phone `+55 11 979924544`, username `@vitorrubio`, profile `https://t.me/vitorrubio`.
3. Passphrase/PIN: yes. User prefers TOTP-style (6 digits, authenticator app if possible).
4. Docker runtime: WSL2.
5. Native Windows testing: console app is acceptable.
6. Container user: low-privilege user required.
7. Allowed roots: must be configured in `.env`.
   - Initial paths requested:
   - Windows: `C:\chi`
   - Windows: `%USERPROFILE%\Documents\chi`
   - Linux: `/home/<user>/chi`
8. Create folders inside allowed roots: yes.
9. Overwrite files: yes, ask approval first time, then remember approval; suggest backup if target is not a git repo.
10. Delete files: same rule as item 9.
11. Default brain mode: `codex_cli`.
12. Container toolchain requirement: .NET 10, latest Node.js, and CLIs for claude/codex/gemini/groq/opencode.
13. Tool policy: `propose_then_approve` (user typed `propose_them_approve`, interpreted as the former).
14. Subagents requested: claude, codex, gemini, groq, opencode, manus.
15. Subagent output mode: `text_and_patch_only`.
16. Allowed roots mounted under `/mnt/projects/...`: yes.
17. Directory map depth: no depth limit inside allowed roots.

## Open points blocking full runtime validation

- Telegram token rotation recommended (token was shared in chat).
- Need concrete executable names/paths for all requested agent CLIs in Linux container.
- Need a defined persistence model for approvals and identities (`.env` only vs sqlite database).

## Sensitive data handling note

- Token reference (masked): `8760014804:AAEQ_...uitY`
- Do not commit real secrets in repository files.
