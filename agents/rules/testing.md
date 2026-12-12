# Testing

- Tests live in `src/DS.Foundation/DS.Foundation.Test` (xUnit).
- Write unit tests only for now. Database-backed tests (DbManagers, FluentMigrator) are deferred.
- Tests that need real credentials or external services go in the `Integration` category (`[Trait("Category", "Integration")]`) and do not run by default. They read credentials from user secrets or environment variables, never from committed files.
- GitHub Actions publica en nuget.org en cada push a la rama `v8.5.0` (workflow `.github/workflows/publish-nuget.yml`). Antes de commitear, ejecutá build y tests unitarios locales:

```bash
dotnet build src/DS.Foundation/DS.Foundation.sln -c Release
dotnet test src/DS.Foundation/DS.Foundation.sln -c Release --filter "Category!=Integration"
```
