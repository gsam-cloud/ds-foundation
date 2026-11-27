# Changelog - DS.Foundation.Authentication

## 9.0.3 - 2026-11-27

### Cambiado (embalaje)

- Metadatos NuGet: licencia SPDX `MIT` y archivo `LICENSE` incluido en el `.nupkg` (validado al empaquetar).

### Documentación

- README: versión de instalación actualizada a 9.0.3.

## 9.0.2 - 2026-11-27

### Cambiado (embalaje)

- Metadatos NuGet compartidos en `Directory.Build.props`: `Authors` DS, licencia SPDX `UNLICENSED`.

### Documentación

- README: versión de instalación actualizada a 9.0.2.

## 9.0.1 - 2026-11-16

### Documentación

- `PublicAPI.Shipped.txt` registra con `*REMOVED*` los `UserId` de tipo `long` e `int` eliminados en 9.0.0.

## 9.0.0 - 2026-11-15

### Cambiado (incompatible)

- `UserToken.UserId` y `UserHelper.UserId` pasan a `Guid`. El claim `NameIdentifier` es el GUID en formato `D`. `UserCode` se deriva del GUID al leer.
- Migración: DS.Security debe emitir GUID en `NameIdentifier` después de actualizar a este paquete. Los tokens con IDs numéricos ya no se interpretan como `long`.

### Agregado

- `UserTokenMapper.ParseUserIdFromClaim`.

### Documentación

- README: migración 9.0 (`UserId` como `Guid`) y ejemplos actualizados.

## 8.4.4 - 2026-11-15

### Cambiado

- La versión sube a 8.4.4 para alinearse con el resto de los paquetes `DS.Foundation.*`. Sin cambios de código ni de API pública.

## 8.4.2 - 2026-10-20

### Agregado

- `UserTokenMapper.ApplicationRolesClaimType` pasa a ser público (`"ApplicationRoles"`, mismo valor que antes).
- `UserTokenMapper.ToClaims(UserToken)`: devuelve los mismos claims, en el mismo formato, que emite `JsonWebTokenService.CreateJwtFromToken`. Pensado para armar la identidad de la cookie en aplicaciones MVC sin repetir el formato de `ApplicationRoles`. Lanza `ArgumentNullException` si el token es `null`.
- `UserTokenMapper.ToClaimsPrincipal(UserToken, string authenticationType)`: atajo que devuelve un `ClaimsPrincipal` autenticado para `SignInAsync`. Lanza `ArgumentException` si `authenticationType` está vacío.

### Cambiado

- `JsonWebTokenService.CreateJwtFromToken` arma los claims con `ToClaims`. Los tokens tienen los mismos claims que antes, con estas diferencias en casos borde, que no cambian lo que leen `TryValidateAndCreateUserToken`, `UserTokenMapper` ni `UserHelper` (ya normalizaban así al leer):
  - Los roles generales se recortan y no se repiten (sin distinguir mayúsculas), y un rol con `|` se emite como varios claims.
  - Una entrada `null` en `ApplicationRoles` ya no emite un claim con el valor `null`.
  - `Username` o `TenantCode` en `null` se emiten como texto vacío en lugar de lanzar `ArgumentNullException`, y un token `null` lanza `ArgumentNullException` en lugar de `NullReferenceException`.

## 8.4.1 - 2026-10-20

### Agregado

- `JwtAuthenticationOptions.ValidIssuers` (`List<string>`, clave `System:Authentication:Jwt:ValidIssuers:0`, variable de entorno `System__Authentication__Jwt__ValidIssuers__0`): emisores adicionales aceptados al validar tokens.
- `JwtAuthenticationOptions.GetAcceptedIssuers()`: `Issuer` (si tiene valor) más las entradas de `ValidIssuers`, recortados, sin vacíos ni repetidos. La comparación con el `iss` del token distingue mayúsculas.
- `JwtAuthenticationOptions.GetDefaultIssuer()`: emisor con el que se firma; `Issuer` si tiene valor, si no la primera entrada válida de `ValidIssuers`.
- `JsonWebTokenService.CreateJwtFromToken(UserToken, string issuer)`: firma con un emisor específico. Lanza `ArgumentException` si está vacío o no es un emisor aceptado.

### Cambiado

- `Issuer` deja de ser obligatoria por sí sola: `Validate()` exige `Issuer` o al menos una entrada en `ValidIssuers`, con el mensaje `System:Authentication:Jwt:Issuer or System:Authentication:Jwt:ValidIssuers is required.`
- `JwtTokenValidation.CreateValidationParameters` y `TryValidateAndCreateUserToken` aceptan cualquiera de los emisores aceptados. Firma, audiencia, algoritmo (HS256), expiración y `ClockSkewSeconds` no cambian.
- `CreateJwtFromToken(UserToken)` firma con `GetDefaultIssuer()`.

### Compatibilidad

- Una aplicación configurada solo con `Issuer` funciona igual que antes, sin cambios.
- Una aplicación configurada solo con `ValidIssuers` necesita esta versión o posterior: las anteriores ignoran `ValidIssuers` y exigen `Issuer`.
- Para cambiar el emisor de los tokens, primero agregar el emisor nuevo a `ValidIssuers` en todas las aplicaciones que validan y desplegarlas; recién después el emisor (DS.Security) empieza a firmar con él. Ver el README.

## 8.4.0 - 2026-10-19

### Agregado

- `UserToken.ApplicationRoles` (`List<UserApplicationRole>`, con `ApplicationCode` y `Roles`): roles del usuario agrupados por aplicación. Viajan en el claim JWT `ApplicationRoles`, separado de `ClaimTypes.Role`.
- `UserToken.Roles` sigue conteniendo solo los roles generales.
- `JsonWebTokenService` y `UserTokenMapper` leen y escriben el claim nuevo. Al leerlo, las entradas con el mismo `ApplicationCode` (sin distinguir mayúsculas) se unen y sus roles no se repiten.
- Compatibilidad: las aplicaciones con versiones anteriores ignoran el claim nuevo, y los tokens emitidos por versiones anteriores producen `ApplicationRoles` vacío.

### Cambiado

- `JsonWebTokenService.CreateJwtFromToken` emite un claim `ClaimTypes.Role` por cada rol general, en lugar de un único claim con los roles separados por `|`. En el JWT, un rol queda como texto y varios como arreglo, y `ClaimsPrincipal.IsInRole` y `[Authorize(Roles = ...)]` funcionan sin procesar nada a mano. Los roles vacíos no se emiten.
- Al leer roles generales (`TryValidateAndCreateUserToken`, `UserTokenMapper` y `UserHelper.Roles`) se aceptan los dos formatos: un claim por rol o valores separados por `|`. Los roles se recortan y no se repiten (sin distinguir mayúsculas). Un rol no puede contener `|`.
- Compatibilidad de versiones anteriores con tokens nuevos: `FromClaimsPrincipal`, `TryValidateAndCreateUserToken` y `UserHelper` ya leían varios claims de rol, pero `UserTokenMapper.FromJsonWebToken` solo lee el primero. Conviene actualizar los consumidores que usan `FromJsonWebToken` antes de que DS.Security emita el formato nuevo.

### Corregido

- `UserTokenMapper.FromJsonWebToken` ya no lanza `ArgumentException` cuando al token le falta `NameIdentifier`, `Name` o `GroupSid`: usa los mismos valores por defecto que `FromClaimsPrincipal` (`0` y texto vacío).

### Documentación

- El paquete incluye la documentación XML (`lib/netstandard2.0/DS.Foundation.Authentication.xml`), este `CHANGELOG.md`, `PublicAPI.Shipped.txt` con la API pública y un `README.md` reorganizado.
- Los metadatos del paquete ya no incluyen la URL ni el commit del repositorio de origen.
- La versión 8.3.3 no se publicó: su contenido está incluido en esta versión.

## 8.3.2 - 2026-05-31

### Cambiado

- La configuración JWT obligatoria se lee de la sección `System:Authentication:Jwt` (`JwtAuthenticationOptions.SectionName`).

## 8.3.1 - 2026-05-31

### Seguridad

- `JsonWebTokenService` valida firma, emisor, audiencia y expiración (HMAC-SHA256) con `JwtAuthenticationOptions`.
- `JwtAuthenticationOptions.Validate()` exige `Issuer`, `Audience` y una `SecretKey` de al menos 32 bytes.
- `JsonWebTokenService.CreateTokenFromJwt` queda obsoleto: usar `TryValidateAndCreateUserToken`.
- La clave de firma embebida en versiones anteriores debe considerarse comprometida.

Estos cambios se documentaron como "8.4.0" en el CHANGELOG raíz, pero esa versión nunca se publicó: se publicaron como 8.3.1 y 8.3.2.

## 8.3.0 - 2026-05-31

### Cambiado (incompatible)

- El paquete pasa a `netstandard2.0` y conserva solo JWT, `UserToken` y `ApiKeyValidator`.
- La integración con ASP.NET Core (JwtBearer, filtros de API key, extensiones de pipeline) pasa al paquete nuevo `DS.Foundation.Authentication.AspNetCore`.

## Historial anterior

Reconstruido desde el historial de git. Las versiones que solo actualizaban el número de versión o dependencias se agrupan como mantenimiento.

- 8.1.28 (2026-05-27): `UserHelper`.
- 8.1.27 (2026-03-28): `UserCode` en el JWT.
- 8.1.26 (2025-04-20): `UserToken.UserCode`.
- 8.1.1 (2024-08-03): JwtBearer exige siempre un token válido; se eliminan `JwtAuthorization` y `DsToken`.
- 8.1.0 (2024-07-16): se eliminan las referencias a RestSharp.
- 8.0.19 - 8.0.26 (2024-06): JwtBearer con inyección de `UserToken`, autorización por API key, `UserToken.TenantCode`.
- 8.0.10 - 8.0.18 (2024-04): emisión de JWT y middleware de autenticación.
- 8.0.1 - 8.0.9 (2024-02/03): migración a .NET 8 y servicios registrables por `IServiceRepository`.
- 6.0.28 - 6.0.30 (2023): primeras versiones.
