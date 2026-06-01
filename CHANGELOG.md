# Changelog

## 8.4.0

### Authentication (breaking)

- JWT: validación criptográfica real (firma, issuer, audience, expiración).
- Nueva configuración obligatoria `System:Authentication:Jwt` (`Issuer`, `Audience`, `SecretKey`, etc.).
- Eliminado `JwtBearerAuthenticationMiddleware`; usar pipeline estándar `UseAuthentication()` + `UseAuthorization()`.
- `JsonWebTokenService.CreateTokenFromJwt` obsoleto; usar `TryValidateAndCreateUserToken`.
- `UserToken` inyectado en ASP.NET Core se obtiene desde `HttpContext.User`, no desde parseo manual del header.
- Rotar `SecretKey` en producción (la clave embebida anterior queda comprometida).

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
