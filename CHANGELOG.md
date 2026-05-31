# Changelog

## 8.3.0

### Authentication (breaking)

- `DS.Foundation.Authentication` pasa a **netstandard2.0** (solo JWT, tokens, `ApiKeyValidator`).
- Nuevo paquete **DS.Foundation.Authentication.AspNetCore** (net8.0) con JwtBearer, middleware, filtros API key y extensiones de pipeline.
- Las apps ASP.NET Core deben referenciar **ambos** paquetes en la misma versión.

### Otros

- `Nullable` deshabilitado en Authentication y Test.
- README empaquetado en cada proyecto NuGet (`PackageReadmeFile`).
- Proyectos `DS.Foundation.NetFramework` y `DS.Foundation.Authentication.NetFramework` incluidos en la solución.
- Eliminado `DS - Backup.Foundation.Data.FluentMigrator.csproj`.
- Post-build de NetFramework copia a `artifacts/lib/DS.Foundation.NetFramework/`.
