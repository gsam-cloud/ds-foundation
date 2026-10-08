# Changelog - DS.Foundation.Authentication.AspNetCore

Versionado según [SemVer](https://semver.org/lang/es/): mayor = cambios incompatibles, menor = funcionalidad nueva compatible, parche = correcciones y documentación.

## 8.3.3 - 2026-10-08

### Documentación

- El paquete incluye la documentación XML (`lib/net8.0/DS.Foundation.Authentication.AspNetCore.xml`), este `CHANGELOG.md`, `PublicAPI.Shipped.txt` con la API pública y un `README.md` reorganizado.
- Los metadatos del paquete ya no incluyen la URL ni el commit del repositorio de origen.
- Sin cambios de código ni de API pública.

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
