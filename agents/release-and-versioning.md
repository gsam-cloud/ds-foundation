# Release and versioning

## Versions

- Each package has its own version (`<AssemblyVersion>` in its `.csproj`; `Version` and `FileVersion` follow it). Packages are not released as a family.
- Follow Semantic Versioning strictly. There is no exception for security fixes: a breaking change always waits for the package's next major version, after the member was marked `[Obsolete]` for at least one minor version.
- When you change a package, bump its version yourself (patch, minor, or major per SemVer) and add the entry to that package's `CHANGELOG.md`. A change that only affects what is packed (docs, packed files) is a patch.
- Packages reference each other with `ProjectReference`, so the published dependency gets the referenced project's version at pack time. When you bump a package that others depend on, check whether the dependents need a bump too.

## Publishing

- Packages are published publicly on nuget.org and also to the team's Gitea NuGet registry, using `src/DS.Foundation/push.sh`. Never run it or publish anything unless the user asks.
- Pack to `artifacts/<topic>/` for local verification.
- Packages are public: treat everything compiled into them as readable by anyone. Never compile secrets, keys, tokens, or internal URLs into the code.
- Do not publish symbol packages, enable SourceLink, or add repository URLs to the packages. The source repository must not be discoverable from the package. This replaces the template rule "Enable SourceLink and symbol packages".
