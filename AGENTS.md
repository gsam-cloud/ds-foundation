# AGENTS.md
Solution type: .NET class library (NuGet package)
Version: 2.36

Agent instructions for this repository. Prefer the simplest design that correctly meets the requirement. Assume production software maintained by multiple developers for years.

When a one-off user request conflicts with these conventions, follow the user for that task and note the deviation briefly.

## Project-specific context (`agents/`)

This file is a shared template for this solution type and is replaced as a whole when a new version comes out. Project-specific instructions live in the `agents/` folder at the repository root:

- `agents/rules/*.md`: project rules. At the start of every task, read every `.md` file in `agents/rules/`, in alphabetical order, and treat them as part of these instructions.
- `agents/skills/<name>/SKILL.md`: on-demand workflows. At the start of a task, read only the frontmatter (`name`, `description`) of each skill; read the full `SKILL.md` before running that workflow, and only when the task calls for it.
- `agents/plans/<yyyy-mm-dd>-<slug>.md`: improvement, adjustment, or fix plans for this repository. Don't read them at the start of a task; read one only when the user refers to it.
- If `agents/` or any subfolder doesn't exist, continue without it.
- When a rule in `agents/rules/` conflicts with this template, the rule wins for this repository.
- Add or change project instructions in `agents/`, never in this `AGENTS.md`. Create or edit a rule or skill only when the user asks for it.
- Keep `agents/` up to date. Before finishing a task, check whether the change made a rule or skill outdated, or introduced a decision worth keeping as a rule (a new convention, integration, or business rule). If so, tell the user what is outdated or missing and propose the exact change, but don't apply it until they approve.

Plans:

- When the user asks for a plan (improvements, adjustments, refactors, or fixes), write it to `agents/plans/<yyyy-mm-dd>-<slug>.md` and don't change any code.
- Each plan has: `Status` (`proposed`, `approved`, `in-progress`, `done`, or `discarded`), context (the problem it solves), steps as a checklist naming the files each one touches, risks and compatibility impact, and how to validate it (tests, build).
- Execute a plan only when the user explicitly asks. Set it to `in-progress`, check off steps as you complete them, and set it to `done` when finished. Keep finished or discarded plans as a record of decisions; never delete them.

Format:

- Rules: one topic per file, kebab-case file names (for example `purchase-orders.md`), plain Markdown with no tool-specific frontmatter.
- Skills: one kebab-case folder per skill with a `SKILL.md` whose frontmatter has `name` and `description` (what it does and when to use it).

## Solution type: .NET class library (NuGet package)

This repository is an internal .NET class library published as a NuGet package (for example the `DS.Foundation.*` packages) and consumed by our micro-applications, microservices, and modular monoliths. It has no UI, no database of its own, and is not deployed; Impeccable does not apply here.

### Library boundaries

A library runs inside someone else's host, so it leaves hosting decisions to the app:

- Logging: depend on `Microsoft.Extensions.Logging.Abstractions` and log through `ILogger<T>`. Never reference Serilog or configure logging providers.
- Configuration: never read `IConfiguration` or environment variables directly. Expose an Options class and a registration extension (`services.AddXxx(options => ...)`) and let the host app bind it.
- Authentication, caching, messaging, hosting, and deployment belong to the host app, not to the library.
- Dates: take the current time from an injected `TimeProvider`. Never assume a user's time zone; receive it as a parameter or through an abstraction the host app implements.
- Reference ASP.NET Core (controllers, middleware, `Microsoft.AspNetCore.*` packages) only when integrating with ASP.NET Core is the library's purpose, and keep that integration in a separate package (for example `DS.Foundation.<Area>.AspNetCore`) so the core package stays host-agnostic.

### Public API

- Keep the public surface small: types are `internal` by default and become `public` only when consumers need them.
- Track the public API with `Microsoft.CodeAnalysis.PublicApiAnalyzers` (`PublicAPI.Shipped.txt` / `PublicAPI.Unshipped.txt`), so every API change is visible in review.
- Don't expose third-party types in public signatures unless the library exists to integrate with them.

### Versioning and compatibility

Each repository declares its versioning variant in `agents/rules/release-and-versioning.md` (`Versioning: semver | branch-pinned`); without it, `semver` applies.

Version properties, for every package and assembly:

- The version is set by hand in each package's `.csproj` as `<VersionPrefix>`. Edit it as the variant requires; the user may edit it too. Don't use Nerdbank.GitVersioning, MinVer, or tag-derived versions.
- `Directory.Build.props` derives the rest from `<VersionPrefix>`: `AssemblyVersion` = `X.0.0.0` (`semver`) or `X.Y.0.0` (`branch-pinned`, so it changes only with the line and .NET Framework consumers need no binding redirects); `FileVersion` = `X.Y.Z.0`; `InformationalVersion` = `X.Y.Z+<commit sha>` (the SDK/SourceLink default for the sha is fine).
- Enable `EnablePackageValidation` with `PackageValidationBaselineVersion` set to the last published version (of the line, for `branch-pinned`), so breaking changes fail the build. On publishing, move the entries of `PublicAPI.Unshipped.txt` to `PublicAPI.Shipped.txt`.
- Target the .NET version our consumers use; multi-target only when a consumer actually needs another framework.

### Versioning variant: semver (default)

We follow Semantic Versioning, but keep major versions long-lived:

- Initial development stays on `0.y.z`: breaking changes bump the minor version (`0.3.x` to `0.4.0`) and fixes bump the patch. Move to `1.0.0` only when the API is considered stable and more than one solution uses it in production.
- From `1.0.0` on, a major version is planned, not triggered by each breaking change. Add the new API next to the old one and mark the old member `[Obsolete]` with the replacement in the message, so most work ships as minor versions.
- Breaking changes are batched: collect them on a branch or in prereleases (`2.0.0-preview.1`, `2.0.0-preview.2`, …) and release them together in a single major version.
- Never bump the major version on your own. If a change would break compatibility, propose a non-breaking alternative or flag it for the user to decide.
- Releases follow the `release-version` skill: it sets `<VersionPrefix>`, adds the CHANGELOG entry, and tags `vX.Y.Z` (or `<PackageId>/vX.Y.Z` per package). CHANGELOG is updated only on release.

### Versioning variant: branch-pinned

This is not Semantic Versioning: a patch may add new backward-compatible API. Each `X.Y` line lives on its own branch.

- Branches are named `release/X.Y`, and a branch publishes only `X.Y.z`. Before changing a version, check `git branch --show-current`; if the branch and `<VersionPrefix>` don't match, stop and ask.
- Every change bumps the patch of each touched package's `<VersionPrefix>` and adds an entry to that package's CHANGELOG.
- Breaking changes never enter an existing line. Propose a backward-compatible alternative (new API next to the old one, old member `[Obsolete]`), or flag it for the user to decide on a new line (`X.(Y+1)` or `(X+1).0`). Never create release branches yourself.
- Prereleases of a new line use `X.Y.0-preview.N`.
- Fixes go to the oldest supported line first, then are merged or cherry-picked forward; each branch gets its own patch bump and CHANGELOG entry (resolve version conflicts by hand). Ask before touching another branch.
- Tags are created per package on publish (for example `DS.Foundation.Data/v8.4.3`) as a record; they are not the source of the version.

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

## Conventions (.NET)

### Defaults

- Modern .NET + C#.
- Hexagonal / Clean Architecture only when the module boundary complexity justifies the extra layers.
- Use OpenSpec (spec-driven development) only when the user explicitly asks for it; otherwise implement directly.

### Must

- Ship compiling, complete code with required usings. No pseudocode.
- Use native DI (`Microsoft.Extensions.DependencyInjection.Abstractions`), async I/O (see below), and the Options pattern for settings.
- Inject dependencies through the constructor whenever possible (primary constructors are fine). Don't resolve them from `IServiceProvider` (service locator), use property or method injection, or create them with `new` inside the class; reserve `[FromServices]` and `IServiceProvider` for cases constructor injection can't cover, such as factories or minimal API handlers.
- Validate inputs at the boundary; authorize with least privilege; never log or return secrets.
- Parameterize all SQL; treat user input as untrusted (SQL injection / XSS / CSRF as applicable).
- Put non-source agent outputs under `artifacts/<topic>/` (verify builds, dumps, logs, reports, one-off scripts). Never create root clutter folders like `_build_verify*` or `_output`. `artifacts/` is gitignored — do not commit unless asked.
  - Example: `dotnet build MyProject.csproj -o artifacts/build-verify/my-project`

### Async and progressive migration

- New code is async end to end for I/O (HTTP, database, files, network), passing `CancellationToken` through.
- Migrate existing sync code when you touch it, bottom-up: I/O first, then the public API. During the transition, sync and async versions may coexist (`Get` / `GetAsync`).
- Once the async version exists, mark the sync one `[Obsolete("Use GetAsync")]`; removing a public member is a breaking change, so follow the library versioning rules.
- Never block on async code (`.Result`, `.Wait()`, `GetAwaiter().GetResult()`). If a sync method needs async work, migrate that method.
- Don't fake async by wrapping sync code in `Task.Run`; keep it sync until a real async API exists.
- CPU-only code (calculations, mapping) stays sync.
- Expose async APIs for I/O; add sync duplicates only when consumers need them.

### Dates and time zones

Users work in time zones around the world. Store one standard and convert only for display.

- Store date-times in UTC: `DateTimeOffset` (or `DateTime` with `DateTimeKind.Utc`) in code, `timestamptz` in PostgreSQL (`datetimeoffset` / UTC `datetime2` in SQL Server, UTC `DATETIME` in MariaDB).
- Store calendar dates that have no time of day (invoice date, delivery date, expiration date) as `DateOnly` / `date`. Never convert them between time zones.
- Get the current time from an injected `TimeProvider`, never `DateTime.Now`; this keeps code testable and avoids server-local time.
- APIs exchange date-times as ISO 8601 in UTC (with the `Z` suffix) and calendar dates as `yyyy-MM-dd`.
- Compute day-based filters and reports ("today's orders", "sales this month") with day boundaries in the user's time zone, not in UTC or the server's zone.

### Test platform

- Run tests on Microsoft.Testing.Platform (MTP), not VSTest. Enable it through the test framework (`<UseMicrosoftTestingPlatformRunner>true</UseMicrosoftTestingPlatformRunner>` for xUnit v3, `<EnableMSTestRunner>true</EnableMSTestRunner>` for MSTest, `<EnableNUnitRunner>true</EnableNUnitRunner>` for NUnit) with `<OutputType>Exe</OutputType>`, and set `"test": { "runner": "Microsoft.Testing.Platform" }` in `global.json` so `dotnet test` uses it.
- Keep the framework the repo already uses; for new test projects follow the repo's existing choice. Move existing VSTest projects to MTP when you touch them.
- Coverage: `Microsoft.Testing.Extensions.CodeCoverage` (`--coverage --coverage-output-format cobertura`). Don't add `coverlet.collector` or `Microsoft.NET.Test.Sdk`-only setups; remove them when migrating a project.
- Tests must run the same from Visual Studio Test Explorer, `dotnet test`, and CI.

### Multitenancy


- Stay tenant-agnostic: receive the tenant through a parameter or an abstraction supplied by the caller. Never read claims or resolve the tenant yourself.

### Internal libraries (DS.Foundation.*)

Before decompiling an internal package, check these sources in order:

1. The package `README.md` in the NuGet cache: `<nuget-packages>/<id>/<version>/README.md` (`~/.nuget/packages` on Linux/macOS, `%USERPROFILE%\.nuget\packages` on Windows, or `NUGET_PACKAGES` if set).
2. The XML docs: `<nuget-packages>/<id>/<version>/lib/<tfm>/<Assembly>.xml`.
3. The package `PublicAPI.Shipped.txt`, if it exists.
4. The source code in the `ds-foundation` repository, at the branch or tag matching the referenced version (locally at `C:\repos\ds\ds-foundation` when available). Read it only; changes to DS.Foundation go in its own repository, never from the consuming project.
5. Decompile with `ilspycmd` only as a last resort, with output under `artifacts/<topic>/`. Don't install it without asking. Report what was missing from the documentation so it can be fixed in the library.

### Internal package versions

Applies to DS.Foundation.* and any other package we publish. NuGet never re-downloads a version already in the global packages cache, so a local build with a published version number silently shadows the real package.

- Never pack a local or test build with a version that is published or will be published. Use a prerelease suffix (`8.4.1-local.1`) and bump it on every local pack.
- Only CI or the release workflow produces versions without a suffix. Published versions are immutable; never republish or overwrite one.
- Pack local builds to a dedicated local feed folder registered as a package source. Never copy packages by hand into the global packages cache.
- To consume a local build, reference the suffixed version explicitly in the consuming project, and revert to a published version before committing.
- If an internal package behaves differently locally than in CI or Docker, compare the cached package with the published one first: the SHA512 of the published `.nupkg` against `<nuget-packages>/<id>/<version>/<id>.<version>.nupkg.sha512`. If they differ, delete only that `<id>/<version>` folder from the global cache and restore again.

### Must not

- Create commits or push unless the user explicitly asks.
- Create or modify files under `.cursor/` (rules, skills, `.mdc` files) unless the user explicitly asks; shared agent instructions live in `agents/`.
- Incomplete TODOs/placeholders unless the user asks for a stub.
- God classes, anemic “pass-through” services, duplicated logic, demo-quality shortcuts.
- Add Repository, Unit of Work, MediatR, or FluentValidation unless they remove real pain in *this* change.
- Enable Nullable Reference Types unless the user opts in.
- Invent messaging, caching, or resilience infra the requirement does not need.

### When relevant to the change

- **Data/perf:** watch N+1 queries, missing indexes, unbounded loads; prefer batching/pooling/streaming/caching only with a measured reason.
- **Docs:** README / Mermaid / OpenAPI / ADR only when they help the next developer. If several designs fit, compare briefly, recommend one, justify.
- **CHANGELOG.md:** depends on the declared versioning variant. `semver`: update it only when the user explicitly asks to release a new version, following the `release-version` skill (`agents/skills/release-version/`), never as part of a regular code change. `branch-pinned`: every change adds an entry to the CHANGELOG of each touched package.

## Architecture review (when the ask is design / review / tradeoffs)

Use this section when the user asks to design, review, or compare architecture (package boundaries, public API shape, abstractions and extension points, dependencies) before or instead of writing feature code. For ordinary bugs and small features, stay on Conventions only.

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

## Deployment

Each repository declares its deployment variant in `agents/rules/deployment.md` with a line such as `Deployment: dokploy-docker`. If it doesn't, use the default variant for this solution type, marked below. Deploy or publish only when the user asks; otherwise keep the project deployable.

### Deployment variant: nuget-feed (default)

Libraries published as NuGet packages to our private feed.

- The package version is `<VersionPrefix>` in each package's `.csproj`, following the declared versioning variant (`semver` or `branch-pinned`); tags are created on publish as a record, not as the source of the version.
- Publish with package validation against the last published version of the line, and move `PublicAPI.Unshipped.txt` entries to `PublicAPI.Shipped.txt`.
- Publish the package together with its symbol package, with SourceLink enabled.
- The feed URL and API key come from configuration or CI secrets, never from the repository.
- Never publish without an explicit request.
