# DS.Foundation.Authentication

Emisión y validación de JWT firmados con HMAC-SHA256, el modelo de usuario autenticado (`UserToken`) y la validación de API keys, **sin depender de ASP.NET Core**.

Úselo en el servicio que emite tokens (por ejemplo DS.Security) y en cualquier proceso que deba validar un token fuera del pipeline HTTP. Para proteger endpoints de ASP.NET Core instale además `DS.Foundation.Authentication.AspNetCore`.

- Target framework: `netstandard2.0`.
- Dependencias: `DS.Foundation`, `Microsoft.IdentityModel.JsonWebTokens`, `Microsoft.Extensions.Options.ConfigurationExtensions`.

## Instalación

```xml
<PackageReference Include="DS.Foundation.Authentication" Version="8.4.0" />
```

## Registro

```csharp
using DS.Foundation.Authentication.Configuration;
using DS.Foundation.Services;
using DS.Foundation.Services.Extensions;

// Enlaza JwtAuthenticationOptions con la sección System:Authentication:Jwt.
builder.Services.AddJwtAuthentication(builder.Configuration);

// Registra JsonWebTokenService y OmniLayerCookieService como scoped.
builder.Services.AddFoundationServices(new IServiceRepository[]
{
    new DS.Foundation.Authentication.Services.ServiceRepository(),
});
```

`AddJwtAuthentication` solo enlaza las opciones: no valida la configuración al arrancar. La validación ocurre al emitir o validar el primer token.

## Configuración

Sección `System:Authentication:Jwt` (`JwtAuthenticationOptions.SectionName`):

| Clave | Tipo | Valor por defecto | Obligatoria |
|---|---|---|---|
| `Issuer` | `string` | `""` | Sí |
| `Audience` | `string` | `""` | Sí |
| `SecretKey` | `string` | `""` | Sí, al menos 32 bytes en UTF-8 |
| `TokenLifetimeMinutes` | `int` | `60` | No |
| `ClockSkewSeconds` | `int` | `30` | No |
| `RequireHttpsMetadata` | `bool` | `true` | No (lo usa el paquete AspNetCore) |

```json
{
  "System": {
    "Authentication": {
      "Jwt": {
        "Issuer": "ds-security",
        "Audience": "mi-sistema",
        "SecretKey": "<se carga desde variables de entorno o un almacén de secretos>",
        "TokenLifetimeMinutes": 60,
        "ClockSkewSeconds": 30
      }
    }
  }
}
```

El emisor y todas las aplicaciones que validan sus tokens deben compartir `Issuer`, `Audience` y `SecretKey`.

API key (`ApiKeyValidator`):

| Clave | Tipo | Valor por defecto | Obligatoria |
|---|---|---|---|
| `System:ApiKey` | `string` | sin valor | Sí para aceptar requests: sin valor, ninguna API key es válida |

## Uso

### Emitir un token

```csharp
using DS.Foundation.Authentication;
using DS.Foundation.Authentication.Services;

var userToken = new UserToken
{
    UserId = 42,
    Username = "jperez",
    TenantCode = "ACME",
    Roles = new List<string> { "admin" },
    ApplicationRoles = new List<UserApplicationRole>
    {
        new UserApplicationRole { ApplicationCode = "CRM", Roles = new List<string> { "ventas" } },
    },
};

string jwt = jsonWebTokenService.CreateJwtFromToken(userToken);
```

El token incluye estos claims:

- `ClaimTypes.NameIdentifier` (`UserId`), `ClaimTypes.Name` (`Username`) y `ClaimTypes.GroupSid` (`TenantCode`).
- Un `ClaimTypes.Role` por cada rol general (`Roles`). En el JWT, un rol queda como texto y varios como arreglo, por ejemplo `["admin","ventas"]`. Así funcionan `User.IsInRole("admin")` y `[Authorize(Roles = "admin")]`.
- `ApplicationRoles`, solo si hay roles de aplicación. Lleva un objeto JSON por aplicación, por ejemplo `{"A":"CRM","R":["ventas"]}`. Con una aplicación el valor es ese objeto; con varias, un arreglo de objetos. Estos roles no se agregan a `ClaimTypes.Role`.

Las fechas `iat` y `exp` se calculan en UTC.

### Validar un token

```csharp
if (jsonWebTokenService.TryValidateAndCreateUserToken(jwt, out UserToken token))
{
    // Firma, emisor, audiencia y expiración válidos.
}
```

`TryValidateAndCreateUserToken` devuelve `false` si el token está vacío, mal formado, vencido, firmado con otra clave o con un claim `ApplicationRoles` que no es JSON válido. Al reconstruir el token:

- `UserCode` toma el valor de `UserId` como texto.
- `Roles` acepta un claim por rol o el formato anterior a 8.4.0, un único claim con los roles separados por `|`. Los roles se recortan y no se repiten (sin distinguir mayúsculas), así que un rol no puede contener `|`.
- Las entradas de `ApplicationRoles` con el mismo `ApplicationCode` (sin distinguir mayúsculas) se unen en una sola, sin roles repetidos.

### Roles por aplicación

```csharp
List<string> rolesEnCrm = token.ApplicationRoles
    .Where(x => string.Equals(x.ApplicationCode, "CRM", StringComparison.OrdinalIgnoreCase))
    .SelectMany(x => x.Roles)
    .ToList();
```

Los tokens emitidos por versiones anteriores a 8.4.0 no traen el claim, y `ApplicationRoles` queda vacío.

### Leer el usuario desde un `ClaimsPrincipal`

```csharp
var helper = new UserHelper(principal);
int id = helper.UserId;                       // 0 si no hay claim
bool puede = helper.IsInRoles("admin", "ventas");
List<string> rolesEnCrm = helper.GetApplicationRoles("CRM"); // vacía si no hay claim ApplicationRoles

UserToken token = UserTokenMapper.FromClaimsPrincipal(principal); // null si no está autenticado
```

### Validar una API key

```csharp
bool valida = apiKeyValidator.IsValid(apiKeyRecibida); // compara con System:ApiKey
```

## Errores frecuentes

| Síntoma | Causa | Solución |
|---|---|---|
| `InvalidOperationException: System:Authentication:Jwt:SecretKey must be at least 32 bytes.` | Clave corta | Usar una clave aleatoria de 32 bytes o más |
| `InvalidOperationException: ... is required.` al emitir un token | Falta `Issuer`, `Audience` o `SecretKey` | Completar la sección `System:Authentication:Jwt` |
| `TryValidateAndCreateUserToken` devuelve siempre `false` | El emisor y el validador no comparten `Issuer`, `Audience` o `SecretKey`, o los relojes difieren más que `ClockSkewSeconds` | Alinear la configuración y la hora de los servidores |
| `OverflowException` en `UserHelper.UserId` | `UserId` mayor que `int.MaxValue` (`UserToken.UserId` es `long`) | Usar `UserTokenMapper.FromClaimsPrincipal` |
| `ApiKeyValidator.IsValid` devuelve siempre `false` | `System:ApiKey` no está configurada | Configurar la clave |

## Qué no hacer

- No guardar `SecretKey` en `appsettings.json` versionado ni en el código: use variables de entorno o un almacén de secretos.
- No usar `JsonWebTokenService.CreateTokenFromJwt`: está obsoleto y lanza `SecurityTokenValidationException` en lugar de devolver `false`. Use `TryValidateAndCreateUserToken`.
- No usar `OmniLayerCookieService.GetCurrentJwt()`: devuelve siempre una cadena vacía.
- No leer los claims de un JWT sin validarlo antes.

## Cambios

Ver [CHANGELOG.md](CHANGELOG.md).
