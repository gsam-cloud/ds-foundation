# Conventions for this repository

These rules adjust the template in `AGENTS.md`. In this repository, the template section "Solution type: .NET class library (NuGet package)" takes precedence over "Conventions (.NET / ASP.NET Core)", which is written for applications.

## Configuration

- New registration extensions take only `Action<TOptions>`: `services.AddXxx(options => ...)`. The library never reads `IConfiguration` and never hardcodes configuration paths.
- Existing public members that read `IConfiguration` (for example `ApiKeyValidator` and `SystemDateTimeProviderService`): add an `Action<TOptions>`-based alternative in the current branch, mark the old member `[Obsolete]` pointing to it, and remove it in the package's next major version. JWT and cryptography members are exempt (see `restricted-areas.md`).
- API key authentication stays a single key, provided by the host through options.

## Logging

- New code logs through `ILogger<T>` (`Microsoft.Extensions.Logging.Abstractions`).
- The custom loggers in `DS.Foundation.WebApi` (`FileSystemWebApiLogger`, `MemoryWebApiLogger`) stay; consumers depend on them. Add `ILogger<T>` support alongside them, not instead of them.

## Time

- `TimeProvider` and `SystemDateTimeProviderService` coexist independently while the user evaluates both from consuming applications. New code may take `TimeProvider`; existing classes keep the abstraction they use. Do not make one delegate to the other.

## Code style

- Nullable reference types stay disabled.
- English and Spanish are both valid for identifiers; there is no consistency rule between them.

## Working style

- Make one local commit per unit of work, with the build and tests passing. The user pushes and opens pull requests.
- Commit messages are short and in Spanish, following the existing history.
