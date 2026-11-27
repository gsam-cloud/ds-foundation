# Changelog - DS.Foundation.Authentication.AspNetCore

## 9.0.3 - 2026-11-27

### Cambiado

- La dependencia pasa a `DS.Foundation.Authentication` 9.0.3. Sin cambios de código ni de API pública.

### Cambiado (embalaje)

- Metadatos NuGet: licencia SPDX `MIT` y archivo `LICENSE` incluido en el `.nupkg` (validado al empaquetar).

### Documentación

- README: versión de instalación actualizada a 9.0.3.

## 9.0.2 - 2026-11-27

### Cambiado

- La dependencia pasa a `DS.Foundation.Authentication` 9.0.2. Sin cambios de código ni de API pública.

### Cambiado (embalaje)

- Metadatos NuGet compartidos en `Directory.Build.props`: `Authors` DS, licencia SPDX `UNLICENSED`.

### Documentación

- README: versión de instalación actualizada a 9.0.2.

## 9.0.1 - 2026-11-16

### Cambiado

- La dependencia pasa a `DS.Foundation.Authentication` 9.0.1. Sin cambios de código ni de API pública.

## 9.0.0 - 2026-11-15

### Cambiado

- Dependencia `DS.Foundation.Authentication` 9.0.0 (`UserId` como `Guid` en `UserToken` inyectado). Sin cambios de API pública en este paquete.

## 8.4.4 - 2026-11-15

### Cambiado

- La dependencia pasa a `DS.Foundation.Authentication` 8.4.4. Sin cambios de código ni de API pública en este paquete.
- La versión sube a 8.4.4 para alinearse con el resto de los paquetes `DS.Foundation.*`.

## 8.4.3 - 2026-10-20

### Cambiado

- La dependencia pasa a `DS.Foundation.Authentication` 8.4.1: `AddJwtBearerAuthentication` acepta tokens cuyo `iss` sea `Issuer` o cualquier entrada de `System:Authentication:Jwt:ValidIssuers`, sin configuración extra. Hace falta al menos una de las dos claves. Sin cambios de código ni de API pública en este paquete.
- Una aplicación configurada solo con `Issuer` funciona igual que antes. Una configurada solo con `ValidIssuers` necesita esta versión o posterior.

## 8.4.2 - 2026-10-19

### Cambiado

- `Microsoft.AspNetCore.Authentication.JwtBearer` pasa de 8.0.10 a 8.0.32. Sin cambios de código ni de API pública.

## 8.4.1 - 2026-10-19

### Corregido

- Alinea en 8.2.1 todos los paquetes de IdentityModel. `Microsoft.AspNetCore.Authentication.JwtBearer` 8.0.10 traía `Microsoft.IdentityModel.Protocols.OpenIdConnect`, `Microsoft.IdentityModel.Protocols` y `System.IdentityModel.Tokens.Jwt` en 7.1.2, mientras `DS.Foundation.Authentication` usa `Microsoft.IdentityModel.Tokens` y `JsonWebTokens` 8.2.1. Microsoft no soporta mezclar versiones de estos paquetes. Ahora el paquete referencia `Microsoft.IdentityModel.Protocols.OpenIdConnect` y `System.IdentityModel.Tokens.Jwt` 8.2.1 en forma directa. Sin cambios de código ni de API pública.

## 8.4.0 - 2026-10-19

### Cambiado

- La dependencia pasa a `DS.Foundation.Authentication` 8.4.0, que emite un claim `ClaimTypes.Role` por rol y agrega los roles por aplicación (claim `ApplicationRoles`). `[Authorize(Roles = ...)]` y `User.IsInRole` funcionan con un claim por rol sin cambios en este paquete.
- La versión sube a 8.4.0 para alinearse con el resto de los paquetes `DS.Foundation.*`. Sin cambios de código ni de API pública.

### Documentación

- El paquete incluye la documentación XML (`lib/net8.0/DS.Foundation.Authentication.AspNetCore.xml`), este `CHANGELOG.md`, `PublicAPI.Shipped.txt` con la API pública y un `README.md` reorganizado.
- Los metadatos del paquete ya no incluyen la URL ni el commit del repositorio de origen.
- La versión 8.3.3 no se publicó: su contenido está incluido en esta versión.

## 8.3.2 - 2026-05-31

- Mantenimiento: alineado con `DS.Foundation.Authentication` 8.3.2 (configuración en `System:Authentication:Jwt`).

## 8.3.1 - 2026-05-31

### Seguridad

- `AddJwtBearerAuthentication` valida firma, emisor, audiencia y expiración con los parámetros de `JwtTokenValidation`.
- Se elimina `JwtBearerAuthenticationMiddleware`, que leía el token sin validarlo. Usar `UseAuthentication()` + `UseAuthorization()`.
- El `UserToken` inyectado se obtiene de `HttpContext.User` (claims ya validados).
- `UseJwtBearerAuthorization(WebApplication, IConfiguration)` queda obsoleto: usar la sobrecarga de `IApplicationBuilder` y `MapControllers().RequireAuthorization()`.

Estos cambios se documentaron como "8.4.0" en el CHANGELOG raíz, pero esa versión nunca se publicó: se publicaron como 8.3.1.

## 8.3.0 - 2026-05-31

- Primera versión: integración con ASP.NET Core 8 extraída de `DS.Foundation.Authentication`.
