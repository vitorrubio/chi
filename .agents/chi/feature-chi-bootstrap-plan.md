# Feature Plan - chi-bootstrap

## Scope
- Create a clean layered baseline for CHI.
- Implement security-critical policies first.
- Deliver Docker/env artifacts required by spec.
- Add unit tests for mandatory policy and session behaviors.

## Steps
1. Scaffold solution/projects and references.
2. Implement domain contracts for approval persistence.
3. Implement application policies and validators.
4. Implement infrastructure for persistence + directory map generation.
5. Wire host startup and env mapping.
6. Add required configuration and container files.
7. Add unit tests for all required security/routing points.
8. Run tests/build and capture limitations.

## Risks
- Local SDK in workspace may be older than required .NET 10.
- Some external agent CLIs may not have stable npm installers.

## Mitigation
- Keep code .NET 10 target, document local SDK gap if test execution is blocked.
- Provide explicit placeholder wrappers for unavailable CLIs and configurable paths.
