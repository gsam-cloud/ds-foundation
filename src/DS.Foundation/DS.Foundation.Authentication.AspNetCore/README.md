# DS.Foundation.Authentication.AspNetCore

Integración con **ASP.NET Core 8** para autenticación DS.

## Requisitos

- Paquete **DS.Foundation.Authentication** (misma versión).
- Host `net8.0` o superior.

## Registro

```csharp
builder.Services.AddJwtBearerAuthentication(builder.Configuration);
builder.Services.AddApiKeyAuthentication();
builder.Services.AddJwtBearerAuthorization(builder.Configuration);

var app = builder.Build();
app.UseAuthentication();
app.UseJwtBearerAuthorization(app.Configuration); // IApplicationBuilder
// Para minimal hosting con endpoints:
// app.MapControllers().RequireAuthorization();
```

## Contenido

- `AddJwtBearerAuthentication` / `JwtBearerAuthenticationMiddleware`
- `AddApiKeyAuthentication`, `ApiKeyAttribute`, `ApiKeyAuthorizationFilter`
- `AddJwtBearerAuthorization` / `UseJwtBearerAuthorization`

## Cambio 8.3.0

Las extensiones de pipeline ASP.NET se movieron desde `DS.Foundation.Authentication` a este paquete.
