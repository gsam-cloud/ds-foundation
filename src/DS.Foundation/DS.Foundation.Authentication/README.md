# DS.Foundation.Authentication

Biblioteca fundacional de autenticación **sin dependencias de ASP.NET Core**.

## Target framework

- `netstandard2.0`

## Contenido

- `JsonWebTokenService` — creación y lectura de JWT (HMAC-SHA256).
- `UserToken`, `UserHelper`
- `ApiKeyValidator` / `IApiKeyValidator`
- Registro DI vía `AddFoundationServices` y `ServiceRepository`

## Uso

```csharp
services.AddFoundationServices(new IServiceRepository[]
{
    new DS.Foundation.Authentication.Services.ServiceRepository()
});
```

## Integración web

Para middleware JwtBearer, filtros API key y extensiones de pipeline, instale también:

**DS.Foundation.Authentication.AspNetCore** (misma versión, p. ej. 8.3.0).

## Dependencias

- DS.Foundation
