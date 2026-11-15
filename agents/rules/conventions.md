# Conventions for this repository

Local adjustments only. For shared .NET rules use `AGENTS.md` and the skill `dotnet-conventions`.

## Configuration

- Existing public members that read `IConfiguration` (for example `ApiKeyValidator` and `SystemDateTimeProviderService`): add an `Action<TOptions>`-based alternative in the current branch, mark the old member `[Obsolete]` pointing to it, and remove it in the package's next major version. JWT and cryptography members are exempt (see `restricted-areas.md`).
- API key authentication stays a single key, provided by the host through options.

## Logging

- The custom loggers in `DS.Foundation.WebApi` (`FileSystemWebApiLogger`, `MemoryWebApiLogger`) stay; consumers depend on them. Add `ILogger<T>` support alongside them, not instead of them.

## Time

- `TimeProvider` and `SystemDateTimeProviderService` coexist independently while the user evaluates both from consuming applications. New code may take `TimeProvider`; existing classes keep the abstraction they use. Do not make one delegate to the other.