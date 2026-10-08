# Package documentation

The packages are public but their source is not, so the files packed into each `.nupkg` are the only documentation consumers and their AI agents get. They must be enough to use the package without decompiling it.

## Files every package ships

| File | Location in the package | Purpose |
|---|---|---|
| `README.md` | root | What the package is for, installation, registration, options, common usage |
| `<Assembly>.xml` | `lib/<tfm>/` | Exact contract of every public member |
| `PublicAPI.Shipped.txt` | root | Complete public surface, one signature per line |
| `CHANGELOG.md` | root | Changes per version and migration notes |

`Directory.Build.props` and `Directory.Build.targets` in `src/DS.Foundation/` pack them for every packable SDK-style project, and packing fails if any of them is missing. Each package keeps its own `README.md`, `CHANGELOG.md`, `PublicAPI.Shipped.txt`, and `PublicAPI.Unshipped.txt` next to its `.csproj`.

## Language

- XML docs and code comments: English.
- `README.md` and `CHANGELOG.md`: Spanish.

## README structure

Use the same sections, in this order, in every package README. Skip a section only when it does not apply.

1. Short description: what problem the package solves and when to use it.
2. Instalación: the `PackageReference` and the packages it requires.
3. Registro: DI registration and pipeline order, with compilable code.
4. Configuración: a table of options with type, default value, and whether it is required.
5. Uso: the common scenarios, with compilable code.
6. Errores frecuentes: exceptions and misconfigurations, and how to fix them.
7. Qué no hacer.
8. Cambios: a link to `CHANGELOG.md`.

Keep READMEs factual: describe what the code does today, not what it should do. When the code has a known limitation, say so.

## XML docs

- `GenerateDocumentationFile` is on for every package. Warning CS1591 (missing XML comment) is suppressed by `Directory.Build.targets` until a package is fully documented; then set `<XmlDocumentationComplete>true</XmlDocumentationComplete>` in its `.csproj`.
- Documentation order: `DS.Foundation` and `DS.Foundation.Authentication` (with `.AspNetCore`) first, then the rest.
- Document what the signature does not say: service lifetime, exceptions and when they are thrown, required options and default values, thread safety, side effects.

## Public API tracking

- `Microsoft.CodeAnalysis.PublicApiAnalyzers` runs on every packable package. RS0016 (symbol missing from the files) and RS0017 (symbol removed but still listed) are build errors.
- When you add a public symbol, add it to `PublicAPI.Unshipped.txt`. When a version is released, move the `Unshipped` lines to `PublicAPI.Shipped.txt`.
- The initial baseline recorded the public surface as it was, without judging it. New types are `internal` by default; shrinking the existing surface waits for each package's next major version.
