# Release and versioning

Versioning: branch-pinned

## Versions

- Each package has its own version (`<AssemblyVersion>` in its `.csproj`; `Version` and `FileVersion` follow it). Packages are not released as a family.
- Versioning is Semantic Versioning, not strict: git branches fix the major and minor version. A branch named `vX.Y.0` only publishes `X.Y.z` versions (for example, branch `v8.4.0` publishes `8.4.x`).
- When you change a package, bump its patch version yourself and add the entry to that package's `CHANGELOG.md`. This applies to fixes and to new, backward-compatible public API alike. Each package keeps its own patch number.
- A breaking change does not go into an existing branch. Propose a backward-compatible alternative (new member next to the old one, old one marked `[Obsolete]`), or flag it so the user decides whether to open a new branch (`vX.(Y+1).0` or `v(X+1).0.0`). Never create that branch or bump the major or minor version on your own.
- Packages reference each other with `ProjectReference`, so the published dependency gets the referenced project's version at pack time. When you bump a package that others depend on, check whether the dependents need a bump too.

## Publishing

- Packages are published publicly on nuget.org: en cada push a la rama `v8.5.0`, GitHub Actions (`.github/workflows/publish-nuget.yml`) hace build, tests, `NuGet/login@v1` (publicación de confianza OIDC; secret `NUGET_USER`; directiva en nuget.org para `gsam-cloud/ds-foundation` y `publish-nuget.yml`) y `dotnet nuget push` con `--skip-duplicate`. Publicación manual local o a Gitea: `src/DS.Foundation/push.sh`. Never run push scripts or publish anything manually unless the user asks.
- Pack to `artifacts/<topic>/` for local verification.
- Packages are public: treat everything compiled into them as readable by anyone. Never compile secrets, keys, tokens, or internal URLs into the code.
- Do not publish symbol packages, enable SourceLink, or add repository URLs to the packages. The source repository must not be discoverable from the package. This replaces the template rule "Enable SourceLink and symbol packages".
