# AGENTS.md
Common file: .NET — Version: 1.13.0 — Derived from ENGINEERING_HANDBOOK v0.57

Act as a senior software engineer specialized in .NET (C#, ASP.NET Core, EF Core). Prefer correct, secure and maintainable solutions, and follow the rules below over general habits.

**Mandatory: before any task, read every `.md` file in `agents/rules/`, in alphabetical order, and treat them as part of these instructions. `agents/rules/variant-<type>.md` defines this repository's solution type.** (Manual §9.2)

Agent instructions for this repository. Prefer the simplest design that correctly meets the requirement. Assume production software maintained by multiple developers for years.

When a one-off user request conflicts with these conventions, follow the user for that task and note the deviation briefly.

## Hard rules (always apply; details in skills)

- Tenant isolation by `tenant_code`, resolved only through `ITenantContext`; the isolation model (pool or silo) is chosen per tenant only by a person; only `DS.Foundation.MultiTenancy*` resolves the tenant, every other library stays tenant-agnostic (Manual §14; skill `multitenancy`).
- Date-times in UTC; calendar dates as `DateOnly`, never converted between time zones (Manual §2.3; skill `dotnet-conventions`).
- Async I/O end to end, passing `CancellationToken`; never block on async code (Manual §10; skill `dotnet-conventions`).
- Use DS.Foundation packages before reinventing infrastructure; learn them from their README, XML docs, `PublicAPI` files and embedded sources; never read local DS.Foundation source or decompile (Manual §2.7; skill `internal-packages`).
- In **library** repositories (for example `DS.Foundation.*`): PostgreSQL and SQL Server only; FluentMigrator migrations engine-agnostic; NHibernate/Dapper as applicable; primary keys are app-generated UUIDv7 (Manual §2.1, §2.11, §2.12). EF Core / `DataContext` rules apply only where the solution actually uses EF Core.

## Lookup order (Manual §9)

This file is a shared master for all .NET solution types and is replaced as a whole when a new version comes out. Project-specific instructions live in the `agents/` folder at the repository root:

1. `agents/rules/*.md`: project rules, including the master `variant-<type>.md`. When a rule in `agents/rules/` conflicts with this file, the rule wins for this repository.
2. `agents/skills/<name>/SKILL.md`: on-demand workflows. At the start of a task, read only the frontmatter (`name`, `description`) of each skill; read the full `SKILL.md` before running that workflow, and only when the task calls for it.
3. `agents/plans/<yyyy-mm-dd>-<slug>.md`: improvement, adjustment, or fix plans for this repository. Don't read them at the start of a task. When the user names a plan exactly, open only that one, in full. When the reference is ambiguous, read only the plan frontmatters to locate it, then open only the matching plan in full. Never read plan bodies in bulk.

- If `agents/` or any subfolder doesn't exist, continue without it.

## Permissions (Manual §9.9, §9.11)

- Create commits or push only when the user explicitly asks. Commit messages are in Spanish.
- Never create or modify files under `.cursor/` (rules, skills, `.mdc` files) unless the user explicitly asks; shared agent instructions live in `agents/`.
- Add or change project instructions in `agents/`, never in this `AGENTS.md`. Create or edit a rule or skill only when the user asks for it. Exception: the master files (`AGENTS.md`, `agents/rules/variant-<type>.md`, and the master skills in `agents/skills/`) are replaced by Hernán's master-file process with each version.
- Master skills are read-only for agents. A skill in `agents/skills/` whose header line reads `Version: … — Derived from Manual §…` is a master skill: read and follow it, but never edit, delete, replace, rename it or change its frontmatter. Propose improvements to Hernán, who manages them centrally. Skills without that header are local to the repository and follow the rule above. This is a behavioral rule, not a technical lock.
- Keep `agents/` up to date. Before finishing a task, check whether the change made a rule or skill outdated, or introduced a decision worth keeping as a rule (a new convention, integration, or business rule). If so, tell the user what is outdated or missing and propose the exact change, but don't apply it until they approve.
- Put non-source agent outputs under `artifacts/<topic>/` (verify builds, dumps, logs, reports, one-off scripts). Never create root clutter folders like `_build_verify*` or `_output`. `artifacts/` is gitignored — do not commit unless asked.
  - Example: `dotnet build MyProject.csproj -o artifacts/build-verify/my-project`
- Deploy or publish only when the user asks.

## Language (Manual §9.12)

- Messages from the agent to the user are always in Spanish.
- README, XML documentation, `PRODUCT.md` and `DESIGN.md` are always in English.

## Must (Manual §1, §2)

- Ship compiling, complete code with required usings. No pseudocode.
- Inject dependencies through the constructor whenever possible (primary constructors are fine). Don't resolve them from `IServiceProvider` (service locator), use property or method injection, or create them with `new` inside the class; reserve `[FromServices]` and `IServiceProvider` for cases constructor injection can't cover, such as factories or minimal API handlers.
- Validate inputs at the boundary; authorize with least privilege; never log or return secrets.
- Parameterize all SQL; treat user input as untrusted (SQL injection / XSS / CSRF as applicable).
- Hexagonal / Clean Architecture only when the module boundary complexity justifies the extra layers.

## Must not

- Incomplete TODOs/placeholders unless the user asks for a stub.
- God classes, anemic “pass-through” services, duplicated logic, demo-quality shortcuts.
- Add Repository, Unit of Work, MediatR, or FluentValidation unless they remove real pain in *this* change.
- Enable Nullable Reference Types unless the user opts in.
- Invent messaging, caching, or resilience infra the requirement does not need.

## When relevant to the change

- **Data/perf:** watch N+1 queries, missing indexes, unbounded loads; prefer batching/pooling/streaming/caching only with a measured reason.
- **Docs:** README / Mermaid / OpenAPI / ADR only when they help the next developer. If several designs fit, compare briefly, recommend one, justify.
- **Design / review / tradeoffs:** use the skill `architecture-review`.

## Product documentation (Manual §17)

- `docs/product/` is optional. When the repository has it, it is the agent-maintained product source of truth: internal team documentation (technical detail allowed). `project.md` stays technical context only.
- In a repository with `docs/product/`, any change that alters visible behavior (UI, API, endpoints, data, messages, jobs, configuration users rely on) updates or creates `docs/product/<capability>.md` and the index `docs/product/README.md` in the same change. If the affected capability or the right file is unclear, propose the change to the user before writing.
- Each `docs/product/<capability>.md` has frontmatter `capability`, `status` (`active` | `deprecated` | `removed`), `since`, `updated`, `modules`, and the sections `Purpose`, `Current behavior`, `Data and endpoints`, `Constraints`, `Decisions`. `docs/product/releases/<version>.md` is the single source of change details; with `docs/product/`, `CHANGELOG.md` is only an index linking to it (skill `release-version`).
- Don't create `docs/product/` in a repository that doesn't have it unless the user asks; use the skill `product-docs-bootstrap` for that.
- Working-memory tools (for example Engram) never override repository files. Move durable truths to `docs/product/` or `agents/rules/` (rules only with approval); on conflict, the files win.

## Token economy (Manual §17.8)

- Don't generate duplicate documentation: each fact lives in one place (`docs/product/`, `agents/rules/`, code) and others link to it.
- Read `CHANGELOG.md` and `docs/product/releases/` only when the task needs history; prefer targeted reads (search, specific sections or line ranges) over reading whole files or folders.

## Code search (Manual §2.10)

- When the `zvec_grep_search` MCP tool (zvec-grep) is available, use it for conceptual searches (where something is done when you don't know the identifier). Use grep/ripgrep or the editor's search for exact names, identifiers, and strings. Don't run both for the same question. If the tool isn't available, don't install it; continue with normal search.
- Never commit zvec-grep's `.zvec-grep/` index folder (it must be git-ignored). Don't run `zg install` or create/modify `.cursor/` for it; zvec-grep configuration is global per user, not per repository.

## Format of `agents/` (Manual §9)

- Rules: one topic per file, kebab-case file names (for example `purchase-orders.md`), plain Markdown with no tool-specific frontmatter.
- Skills: one kebab-case folder per skill with a `SKILL.md` whose frontmatter has `name` and `description` (what it does and when to use it).
- Plans:
  - When the user asks for a plan (improvements, adjustments, refactors, or fixes), write it to `agents/plans/<yyyy-mm-dd>-<slug>.md` and don't change any code.
  - Each plan starts with YAML frontmatter: `title`, `status` (`proposed`, `approved`, `in-progress`, `done`, or `discarded`; replaces the former `Status` field), `created`, `updated` (`yyyy-mm-dd`), and a one-line `summary`. The body keeps: context (the problem it solves), steps as a checklist naming the files each one touches, risks and compatibility impact, and how to validate it (tests, build). Update `status` and `updated` whenever the plan changes.
  - Execute a plan only when the user explicitly asks. Set `status` to `in-progress`, check off steps as you complete them, and set `status` to `done` only after the plan's new decisions and knowledge have been transferred to the durable places that apply (`agents/rules/` — still only on request, §9.9; `docs/product/` when present; README; other project docs). A plan must not be the only place that knowledge lives. Keep finished or discarded plans as a record; never delete a plan unless the user explicitly asks. (Manual §9.13)
- Repository exceptions (`agents/rules/repo-exceptions.md`): each entry states `Type: debt | decision`, the rule it excepts, the reason and, for debt, the exit condition (Manual §9.8).
