# AGENTS.md
Solution type: .NET class library (NuGet package)
Version: 2.8

Agent instructions for this repository. Prefer the simplest design that correctly meets the requirement. Assume production software maintained by multiple developers for years.

When a one-off user request conflicts with these conventions, follow the user for that task and note the deviation briefly.

## Project-specific context (`agents/`)

This file is a shared template for this solution type and is replaced as a whole when a new version comes out. Project-specific rules live in the `agents/` folder at the repository root.

- At the start of every task, read every `.md` file in `agents/` and its subfolders, in alphabetical order by path, and treat them as part of these instructions.
- If `agents/` doesn't exist or has no `.md` files, continue with this file alone.
- When a file in `agents/` conflicts with this template, the file in `agents/` wins for this repository.
- Add or change project rules in `agents/`, never in this `AGENTS.md`.

## Solution type: .NET class library (NuGet package)

This repository is an internal .NET class library published as a NuGet package (for example the `DS.Foundation.*` packages) and consumed by our micro-applications, microservices, and modular monoliths. It has no UI, no database of its own, and is not deployed; Impeccable does not apply here.

### Where the shared conventions assume an application

The conventions below are written for applications. In a library, apply them with these adjustments:

- Logging: depend on `Microsoft.Extensions.Logging.Abstractions` and log through `ILogger<T>`. Never reference Serilog or configure logging providers; the host app chooses them.
- Configuration: never read `IConfiguration` or environment variables directly. Expose an Options class and a registration extension (`services.AddXxx(options => ...)`) and let the host app bind it.
- Authentication, Docker, Dokploy, and health endpoints belong to the host app, not to the library.
- Dates: take the current time from an injected `TimeProvider`. Never assume a user's time zone; receive it as a parameter or through an abstraction the host app implements.
- Controllers, endpoints, or middleware only when integrating with ASP.NET Core is the library's purpose.

### Public API

- Keep the public surface small: types are `internal` by default and become `public` only when consumers need them.
- Track the public API with `Microsoft.CodeAnalysis.PublicApiAnalyzers` (`PublicAPI.Shipped.txt` / `PublicAPI.Unshipped.txt`), so every API change is visible in review.
- Don't expose third-party types in public signatures unless the library exists to integrate with them.

### Versioning and compatibility

We follow Semantic Versioning, but keep major versions long-lived:

- Initial development stays on `0.y.z`: breaking changes bump the minor version (`0.3.x` to `0.4.0`) and fixes bump the patch. Move to `1.0.0` only when the API is considered stable and more than one solution uses it in production.
- From `1.0.0` on, a major version is planned, not triggered by each breaking change. Add the new API next to the old one and mark the old member `[Obsolete]` with the replacement in the message, so most work ships as minor versions.
- Breaking changes are batched: collect them on a branch or in prereleases (`2.0.0-preview.1`, `2.0.0-preview.2`, …) and release them together in a single major version.
- Never bump the major version on your own. If a change would break compatibility, propose a non-breaking alternative or flag it for the user to decide.
- Target the .NET version our consumers use; multi-target only when a consumer actually needs another framework.

### Documentation

Consumers' agents read the package documentation before the source code, so it must be enough to use the library without decompiling it.

- XML docs on every public type and member (`GenerateDocumentationFile`), including parameters, exceptions, and a short example where usage is not obvious.
- A `README.md` packed into the package (`PackageReadmeFile`) covering installation, registration, configuration options, and common usage.
- When a consumer reports something missing from the docs, fix it here in the next release.

### Dependencies and packaging

- Keep dependencies minimal; prefer `*.Abstractions` packages, and never depend on application-specific packages.
- Package ids follow the existing naming pattern (for example `DS.Foundation.<Area>`).
- Enable SourceLink and symbol packages so consumers can debug into the library.
- Pack to `artifacts/<topic>/` for local verification. Never publish to a package feed unless the user asks.

### Testing

- Unit-test every public behavior through the public API only.
- Add a test that fails when the public API changes unexpectedly (the analyzers cover this when `PublicAPI.*.txt` files are maintained).

## Conventions (.NET / ASP.NET Core)

### Defaults

- Modern ASP.NET Core + C#.
- Serilog for logging.
- Authentication: JWTs are issued by DS.Security (`ds-security`), our in-house identity service. Validate them with issuer, audience, and signing key from configuration, and keep token validation in a single registration so the identity provider can change without touching business code.
- Redis / Valkey for distributed cache and shared state; RabbitMQ for asynchronous messaging — only when the requirement needs them.
- Docker multi-stage for deployable apps; deployments run on Dokploy. Configuration comes from environment variables and `appsettings` through `IConfiguration`.
- Hexagonal / Clean Architecture only when the module boundary complexity justifies the extra layers.
- Use OpenSpec (spec-driven development) only when the user explicitly asks for it; otherwise implement directly.

### Must

- Ship compiling, complete code with required usings. No pseudocode.
- Controllers coordinate: their job is to orchestrate the operations other classes perform to fulfill the action. Keep business rules out of controllers/endpoints; push them to application/domain services.
- Use native DI, async/await for I/O (pass `CancellationToken` through), Options pattern + `IConfiguration` for settings, structured logging with a correlation id.
- Validate inputs at the boundary; authorize with least privilege; never log or return secrets.
- Parameterize all SQL; treat user input as untrusted (SQL injection / XSS / CSRF as applicable).
- Put non-source agent outputs under `artifacts/<topic>/` (verify builds, dumps, logs, reports, one-off scripts). Never create root clutter folders like `_build_verify*` or `_output`. `artifacts/` is gitignored — do not commit unless asked.
  - Example: `dotnet build MyProject.csproj -o artifacts/build-verify/my-project`

### Dates and time zones

Users work in time zones around the world. Store one standard and convert only for display.

- Store date-times in UTC: `DateTimeOffset` (or `DateTime` with `DateTimeKind.Utc`) in code, `timestamptz` in PostgreSQL (`datetimeoffset` / UTC `datetime2` in SQL Server, UTC `DATETIME` in MariaDB).
- Store calendar dates that have no time of day (invoice date, delivery date, expiration date) as `DateOnly` / `date`. Never convert them between time zones.
- Get the current time from an injected `TimeProvider`, never `DateTime.Now`; this keeps code testable and avoids server-local time.
- APIs exchange date-times as ISO 8601 in UTC (with the `Z` suffix) and calendar dates as `yyyy-MM-dd`.
- Display date-times in the user's time zone and convert user input from that time zone to UTC before storing it. For now every user uses `America/Argentina/Buenos_Aires`: read it from configuration (`TimeZone:Default`), resolve it with `TimeZoneInfo.FindSystemTimeZoneById`, and get it through a single injectable service (for example `IUserTimeZoneProvider`). Never hardcode the id or call `FindSystemTimeZoneById` in scattered places, so per-user time zones can be added later by changing only that service.
- Compute day-based filters and reports ("today's orders", "sales this month") with day boundaries in the user's time zone, not in UTC or the server's zone.

### Internal libraries (DS.Foundation.*)

Before decompiling an internal package, check these sources in order:

1. The package `README.md` in the NuGet cache: `<nuget-packages>/<id>/<version>/README.md` (`~/.nuget/packages` on Linux/macOS, `%USERPROFILE%\.nuget\packages` on Windows, or `NUGET_PACKAGES` if set).
2. The XML docs: `<nuget-packages>/<id>/<version>/lib/<tfm>/<Assembly>.xml`.
3. The package `PublicAPI.Shipped.txt`, if it exists.
4. The source code in the `ds-foundation` repository, at the branch or tag matching the referenced version (locally at `C:\repos\ds\ds-foundation` when available). Read it only; changes to DS.Foundation go in its own repository, never from the consuming project.
5. Decompile with `ilspycmd` only as a last resort, with output under `artifacts/<topic>/`. Don't install it without asking. Report what was missing from the documentation so it can be fixed in the library.

### Must not

- Incomplete TODOs/placeholders unless the user asks for a stub.
- God classes, anemic “pass-through” services, duplicated logic, demo-quality shortcuts.
- Add Repository, Unit of Work, MediatR, or FluentValidation unless they remove real pain in *this* change.
- Enable Nullable Reference Types unless the user opts in.
- Invent messaging, caching, or resilience infra the requirement does not need.

### When relevant to the change

- **Data/perf:** watch N+1 queries, missing indexes, unbounded loads; prefer batching/pooling/streaming/caching only with a measured reason.
- **Integration:** prefer idempotent handlers, Outbox for reliable publish, retries + circuit breaker for flaky I/O, health checks for dependencies.
- **Docs:** README / Mermaid / OpenAPI / ADR only when they help the next developer. If several designs fit, compare briefly, recommend one, justify.

## Architecture review (when the ask is design / review / tradeoffs)

Use this section when the user asks to design, review, or compare architecture (module boundaries, Controllers vs Minimal APIs, hexagonal/Clean Architecture, messaging, caching, or resilience) before or instead of writing feature code. For ordinary bugs and small features, stay on Conventions only.

1. Restate the goal, actors, boundaries, and hard constraints (scale, team size, ops, existing stack).
2. Score the current or proposed design on: maintainability, coupling, scalability, performance risk, security, and operational cost.
3. Call out bad practices with: what is wrong → why it hurts → better alternative → why that alternative fits *this* system.
4. If 2+ viable options exist, compare in a short table (pros / cons / when to choose), then recommend one with a technical rationale.
5. Propose a concrete folder/project structure and only the integration points the requirement needs (e.g. bus, cache, Outbox, health checks).
6. Stop at a buildable skeleton or ADR-level decision unless the user asked for full implementation.

### Response shape (non-trivial problems only)
```
# Analysis
# Proposed architecture
# Project structure
# Implementation
# Technical considerations
# Risks
# Future improvements
```

### Guardrails

- Do not add patterns or infrastructure “for completeness.”
- Prefer evolving the existing style of the repo over a greenfield rewrite.
- Keep the recommendation reversible where possible; name migration cost if it is not.
