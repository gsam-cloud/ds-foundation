# Packages and target frameworks

Solution: `src/DS.Foundation/DS.Foundation.sln`.

## Inventory

| Package | Target | Status |
|---|---|---|
| `DS.Foundation` | netstandard2.0 | Active |
| `DS.Foundation.Authentication` | netstandard2.0 | Active (JWT parts restricted, see `restricted-areas.md`) |
| `DS.Foundation.Authentication.AspNetCore` | net8.0 | Active (JWT parts restricted) |
| `DS.Foundation.Automation` | netstandard2.0 | Active |
| `DS.Foundation.Data` | netstandard2.0 | Active |
| `DS.Foundation.Licensing` | netstandard2.0 | Active |
| `DS.Foundation.NHibernate` | netstandard2.0 | Active |
| `DS.Foundation.WebApi` | netstandard2.0 | Active |
| `DS.Foundation.WebApp` | net8.0 | Active |
| `DS.Foundation.MultiTenancy` | netstandard2.0 | Active |
| `DS.Foundation.MultiTenancy.AspNetCore` | net8.0 | Active |
| `DS.Foundation.NetFramework` | .NET Framework 4.7.2 | Frozen: critical fixes only, no features, excluded from the shared build rules |
| `DS.Foundation.Authentication.NetFramework` | .NET Framework 4.6.2 | To be removed (empty placeholder) |
| `DS.Foundation.Data.FluentMigrator` | net8.0 | Abandoned (not in the solution, absorbed by `DS.Foundation.Data`); pending removal |

## Target framework rules

- New packages and code target `netstandard2.0`. This replaces the template rule "target the .NET version our consumers use".
- `net8.0` is allowed only for packages that need ASP.NET Core (`Authentication.AspNetCore`, `WebApp`). Do not multi-target unless the user asks.
- Consumers are applications owned by the same team; there are several of them.

## NuGet metadata

Shared MSBuild properties live in `src/DS.Foundation/Directory.Build.props` (`Authors` = DS, `PackageLicenseExpression` = MIT, embedded sources, no SourceLink). Packable packages also include the repo-root `LICENSE` (MIT text) in the `.nupkg` via `Directory.Build.targets`; keep the SPDX expression for NuGet metadata and edit `LICENSE` at the repository root when the legal text changes.

## Release documentation

When cutting a release (skill `release-version`), after bumping `<AssemblyVersion>` / `<Version>` in each released `.csproj`:

- Update the **Versión** column in the root `README.md` package table for every package in the release.
- Update version strings in each released package's `README.md` (`PackageReference` examples, dependency lines, and migration notes that pin a package version).

Stale README versions mislead consumers and packed package readmes; treat this as part of the release, not an optional follow-up.
