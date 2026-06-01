# DS.Foundation.Authentication

Biblioteca fundacional de autenticación **sin dependencias de ASP.NET Core**.

## Target framework

- `netstandard2.0`

## Contenido

- `JsonWebTokenService` — emisión y validación de JWT (HMAC-SHA256).
- `JwtAuthenticationOptions`, `AddJwtAuthentication`
- `UserToken`, `UserTokenMapper`, `UserHelper`
- `ApiKeyValidator` / `IApiKeyValidator`
- Registro DI vía `AddFoundationServices` y `ServiceRepository`

## Configuración JWT

```json
{
  "System": {
    "Authentication": {
      "Jwt": {
        "Issuer": "your-system-code",
        "Audience": "your-system-code",
        "SecretKey": "<minimum-32-bytes-secret>",
        "TokenLifetimeMinutes": 60,
        "ClockSkewSeconds": 30
      }
    }
  }
}
```

## Uso

```csharp
services.AddJwtAuthentication(configuration);
services.AddFoundationServices(new IServiceRepository[]
{
    new DS.Foundation.Authentication.Services.ServiceRepository()
});

// Emisión
var jwt = jsonWebTokenService.CreateJwtFromToken(userToken);

// Validación
if (jsonWebTokenService.TryValidateAndCreateUserToken(jwt, out var token))
{
    // token validado
}
```

## Integración web

Para JwtBearer, filtros API key y autorización, instale también:

**DS.Foundation.Authentication.AspNetCore** (misma versión, p. ej. 8.4.0).

## Dependencias

- DS.Foundation
