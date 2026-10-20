# Roadmap de DS.Foundation.*

Plan de evolución de las librerías según `AGENTS.md` y las reglas de `agents/`. Reemplaza a la auditoría del 2026-06-02.

Cada ítem se ejecuta como una unidad de trabajo con su propio commit, build y tests en verde, y la versión del paquete afectado actualizada según `agents/rules/release-and-versioning.md`: la rama de git fija la versión mayor y menor, y cada cambio sube el último número.

## Acciones manuales pendientes (fuera del alcance de los agentes)

- **Rotar las credenciales de los tests** (`DS.Foundation.Test/WebApiClientTests.cs`, `DS.Foundation.Test/appsettings.json`). El historial de git no se reescribe.
- **Cifrado:** desde DS.Foundation 8.4.0, `DsCryptographyService` recibe `IOptions<CryptographyOptions>`, que ya no tiene clave ni IV por defecto, y falla si la aplicación no los carga. Antes de actualizar cada aplicación que lo usa, cargar valores propios con `services.Configure<CryptographyOptions>(...)`. Los datos cifrados con la clave por defecto de la versión 8.3.2 (pública, compilada en un paquete de nuget.org) se descifran cargando temporalmente esa clave y se vuelven a cifrar con la propia.
- **JWT:** cualquier cambio se planifica aparte y solo por indicación explícita.
- **JWT: nuevo emisor de DS.Security** (`DS.Foundation.Authentication` 8.4.1 y `.AspNetCore` 8.4.3, `ValidIssuers`). DS.Security va a emitir los tokens de `/oauth` con un emisor nuevo (la URL base del servicio, `https://security.<dominio>`). Orden obligatorio: primero cada consumidor actualiza el paquete, agrega el emisor nuevo en `System:Authentication:Jwt:ValidIssuers` (manteniendo `Issuer`) y se despliega; recién después DS.Security empieza a emitir con él. Consumidores relevados en `C:\repos` el 2026-10-20 (sin copias en `legacy`, `tmp`, `pru`, `*-old` ni `*-bad`):
  - Con `DS.Foundation.Authentication.AspNetCore` (pasar a 8.4.3):
    - [ ] `ds-security` (AspNetCore 8.4.2 y Authentication 8.4.0, también `DS.Security.Tests`): pasar a 8.4.3 y 8.4.1 y emitir con `CreateJwtFromToken(token, issuer)` en `/oauth`. Es el último paso del rollout.
    - [ ] `ds-http-audit-trait` (`DS.WebApi.Audit.Trail`, 8.3.2 en ambos paquetes). Al subir incorpora también los cambios de roles de 8.4.0.
  - Solo con `DS.Foundation.Authentication` 8.3.x (pasar a 8.4.1 si validan tokens de DS.Security con `JsonWebTokenService`):
    - [ ] `ds-geriatrico`, `ds-gestion`, `gsam-storesys-companion-web`, `gst-aptivian-target`, `gst-aptivian-politicas-comerciales` (8.3.3), `gst-onebox-app`, `gst-onebox-services` (`GST.OneBox.ERP.Api`), `hqs-mantenimiento`, `pp-mantenimiento`, `hqs-shazam-erp`.
    - [ ] Wrappers `hqs-databridge-erp-gescom-api-wrapper`, `hqs-databridge-erp-gescom-db-wrapper`, `hqs-databridge-erp-netegia-api-wrapper` (8.3.3) y `hqs-databridge-erp-odoo-api-wrapper`.
  - Con versiones 6.0.x, 8.0.x u 8.1.x (anteriores a la validación estricta de 8.3.1, con su propia integración ASP.NET Core): revisar en cada uno cómo validan el token antes del cambio de emisor.
    - [ ] `as-financial-metrics`, `ds-automation` (también en `hqs/`), `ds-configuration`, `ds-gps-tracker` (también en `j23/`), `ds-identity`, `gst-aptivian-compras`, `hqs-databridge` (`gst/` y `hqs/`), `hqs-databridge-yavu-axum` (`gst/` y `hqs/`), `hqs-empresas` (`hqs/` y `j23/`), `hqs-etl-powerbi`, `hqs-forms`, `jbl-intranet` (`jbl/` y `j23/`), `crm` (`j23/`), `datahub` (`tt/`).

## Prioridad alta (revisión de código del 2026-10-19)

Corregir antes que el resto de las fases. Salvo que se indique, ninguna corrección rompe compatibilidad.

- **Fin de soporte de .NET 8 (10/11/2026).** Planificar el paso a .NET 10 de `DS.Foundation.Authentication.AspNetCore`, `DS.Foundation.WebApp`, el proyecto de tests y las dependencias `Microsoft.Extensions.*` 8.0.x. Cambiar el target framework rompe compatibilidad para consumidores en .NET 8: decidir si se multi-apunta durante la transición.
- **`Hash` no es thread-safe** (`Effortless/Hash.cs`): comparte una instancia de MD5/SHA1/SHA256/SHA384/SHA512 entre todos los hilos. `DsCryptographyService.CreateHash` usa la de SHA1, así que con requests concurrentes puede devolver hashes incorrectos o lanzar excepciones. Crear y descartar el algoritmo en cada llamada.
- **Path traversal al escribir archivos:** `DataFileHttpUploader.SaveToTemp` (DS.Foundation) y `HttpDataFileUploader.SaveToTemp` (WebApi) combinan la carpeta con `file.FileName` sin validarlo, y `FileSystemWebApiLogger` hace lo mismo con `TenantCode` y el endpoint. Usar `Path.GetFileName` y verificar que la ruta final quede dentro de la carpeta.
- **Licenciamiento: una clave mal escrita hace caer la aplicación.** El bucle `for (i <= 36)` de `EncriptadorAlfanumerico.cs:92` se sale de la tabla. También lanzan excepción las minúsculas, una cantidad de grupos distinta de 3, una aplicación no registrada (`KeyNotFoundException`) y un número de días fuera de rango. Normalizar la entrada y marcar la clave como `Invalida` en lugar de lanzar excepciones.
- **Licenciamiento: `CPUScanner` ejecuta código máquina** x86/x64 en memoria ejecutable sin verificar `VirtualAlloc`. En ARM64, o si un antivirus bloquea esa memoria, el proceso termina sin poder capturar el error. Verificar sistema operativo, arquitectura y puntero nulo, o reemplazar CPUID por un identificador estable.
- **WebApi: un 401 no renueva el token.** Desde WebApi 8.4.1 el token se renueva al vencer (`ExpiresAt`), pero si el servidor lo revoca antes, los requests siguen fallando con 401 hasta que vence. Renovar y reintentar una vez al recibir 401 (hay que poder reconstruir el contenido del request). El refresh token se devuelve, pero la renovación vuelve a usar usuario y contraseña.

Corregido en DS.Foundation 8.4.1, DS.Foundation.Data 8.4.1 y DS.Foundation.WebApi 8.4.1 (ver cada `CHANGELOG.md`): `BufferProductorConsumidor`, `RunCmd` (salida de errores y `ExitCode`), `DateTimeRange.GetDateTimeRange`, `Bytes` (`FileMode` y modo global en `DsCryptographyService`), cadenas de conexión y `TrustServerCertificate`, `Reset()` de PostgreSQL y SQL Server, `GetHashCode` de las entidades, vencimiento de tokens OAuth2, credenciales compartidas en `WebApiOAuth2Authorizer`, claves de `MemoryWebApiLogger` y `BagContainer`, `Clone()`, `SlackNotifier` y la recursión entre `SendAsync` y `Authorize`.

## Fase 1: documentación empaquetada (completa, pendiente de publicar)

Cada paquete publica `README.md`, XML docs, `PublicAPI.Shipped.txt` y `CHANGELOG.md`.

- [x] `agents/` con las reglas del repositorio.
- [x] `Directory.Build.props` y `Directory.Build.targets`: XML docs, empaquetado de los 4 archivos (el pack falla si falta alguno), sin SourceLink ni símbolos.
- [x] Línea base de `PublicAPI.Shipped.txt` y analizador con RS0016/RS0017 como error.
- [x] `CHANGELOG.md` por paquete, reconstruido desde el historial; el `CHANGELOG.md` raíz es un índice.
- [x] README por paquete con estructura común.
- [x] Publicar la versión 8.4.0 de los 9 paquetes:
  - DS.Foundation: correcciones de cifrado, fechas y buffer.
  - Authentication: roles por aplicación y un claim por rol.
  - Data: marca `ScanInExecutingAssembly` como obsoleto.
  - WebApp: menú filtrado por rol de aplicación.
  - El resto: solo documentación y alineación de versión.

  Orden: `DS.Foundation` primero, luego Authentication y Data, y después los paquetes que dependen de ellos.

## Fase 2: XML docs completos

Quitar la supresión de CS1591 paquete por paquete a medida que se documenta.

1. `DS.Foundation`
2. `DS.Foundation.Authentication` y `DS.Foundation.Authentication.AspNetCore` (solo documentación en la parte JWT)
3. `DS.Foundation.Data`, `DS.Foundation.WebApi`
4. `DS.Foundation.NHibernate`, `DS.Foundation.WebApp`, `DS.Foundation.Licensing`, `DS.Foundation.Automation`

## Fase 3: build centralizado

- `Directory.Packages.props` con las versiones de dependencias centralizadas, sin cambiar ninguna versión.
- `global.json` para fijar el SDK, con `"test": { "runner": "Microsoft.Testing.Platform" }`.
- Tests en Microsoft.Testing.Platform (hoy usan VSTest con `Microsoft.NET.Test.Sdk` y `xunit.runner.visualstudio`) y cobertura con `Microsoft.Testing.Extensions.CodeCoverage` en lugar de `coverlet.collector`. xunit 2.x está marcado como obsoleto (deprecated): evaluar `xunit.v3`.
- Metadatos de los paquetes en `Directory.Build.props`: `Authors` (hoy es igual al id del paquete) y licencia (`PackageLicenseExpression` o `PackageLicenseFile`). `DS.Foundation.NHibernate` tiene la descripción "Package Description".
- `Microsoft.IdentityModel.*`: desde `DS.Foundation.Authentication.AspNetCore` 8.4.1 todos quedan en 8.2.1, con referencias directas a `Protocols.OpenIdConnect` y `System.IdentityModel.Tokens.Jwt` porque JwtBearer 8.0.10 pide 7.1.2. Al pasar a .NET 10, quitar esas referencias si JwtBearer 10.x ya trae la misma versión que `DS.Foundation.Authentication`, o actualizarlas juntas. `JwtBearerIntegrationTests.IdentityModelAssemblies_ShareOneVersion` falla si vuelven a mezclarse.
- `System.Management` está en 9.0.8 cuando el resto de las dependencias está en 8.x, y solo lo usa `HDScanner`, que es código muerto. Quitar la dependencia.
- El proyecto de tests tiene versión 8.3.0. `push.sh` publica `8.4.*` escrito a mano y sin correr los tests antes.
## Fase 4: limpieza

- Eliminar `DS.Foundation.Authentication.NetFramework` (placeholder vacío).
- Dar de baja `DS.Foundation.Data.FluentMigrator` (sin código, fuera de la solución, referencia FluentMigrator 5.0.0 mientras `DS.Foundation.Data` usa 6.2.0). Decidir si se depreca en nuget.org.
- Mover a la categoría `Integration` los tests que usan credenciales reales, leyéndolas de user secrets o variables de entorno. Hoy ningún test tiene ese trait, así que el filtro `Category!=Integration` no excluye nada, y `WebApiClientTests` se conecta a un servidor externo real sin aserciones.
- Quitar `DS.Foundation.WebApi/.cursor/rules/ds-foundation-http-async.mdc`, que contradice `AGENTS.md` (dice que marcar `[Obsolete]` el método sync es opcional).
- Código muerto en Licensing: `CPU1`, `CodificadorNumerico` y `HDScanner`. `AutoTest` es público y `SecretoNumero36Test` siempre devuelve `true`.
- [x] `push.sh`: leer las credenciales de variables de entorno.

## Fase 5: convenciones de librería

- Alternativas basadas en `Action<TOptions>` para los miembros que leen `IConfiguration` (`ApiKeyValidator`, `SystemDateTimeProviderService`), marcando los actuales `[Obsolete]`.
- `ILogger<T>` en paralelo a los loggers propios de `DS.Foundation.WebApi`.
- Soporte de `TimeProvider` en paralelo a `SystemDateTimeProviderService`.
- `TimeProvider` y zona horaria del usuario en `DateTimeRange` (hoy usa `DateTime.Now`, hora del servidor) y en Licensing (`ClaveDeActivacion` y `GestorDeLicenciamiento` usan `DateTime.Now`: atrasar el reloj extiende la licencia, y el estado se calcula una sola vez en el constructor).
- `DapperAuditableEntity.UpdateDateTime` guarda `DateTime.Now`. Agregar una propiedad en UTC y marcar la actual `[Obsolete]`.

## Fase 6: calidad y robustez

- `WebApiClient`: dejar de ocultar errores de transporte y validar la respuesta antes de deserializar.
- `MySqlDbManager.ListDatabases`: escribe los nombres en consola y devuelve siempre una lista vacía.
- DbManagers: `MySqlDbManager.Reset` interpola el nombre de la base sin comillas (PostgreSQL y SQL Server lo entrecomillan desde Data 8.4.1), y ningún `Reset` puede borrar una base con otras sesiones abiertas. Separar las operaciones administrativas de las de uso normal.
- Reemplazar `.GetAwaiter().GetResult()` por código asíncrono donde haya I/O. `SlackNotifier.SendMessage` sigue siendo sincrónico porque lo exige `ISystemNotifier`: agregar `SendMessageAsync` a la interfaz en la próxima versión mayor.
- Redactar datos sensibles (headers `Authorization`, cuerpos con credenciales) en los logs de `DS.Foundation.WebApi`.
- `AddMapsterTypeAdapters` no hace nada (el código está comentado). Marcarlo `[Obsolete]`.
- `AddNHibernate` solo carga los mapeos de su propio ensamblado y escribe el SQL en consola con PostgreSQL. Agregar una sobrecarga que reciba los ensamblados de mapeo.
- La vista del menú de `DS.Foundation.WebApp` no dibuja `SelectedClass` ni `OnClick`.
- `WebApiClient` agrega cada respuesta a `BagContainer` sin límite, y cada `WebApiConsumerContext` crea su propio `HttpClient`.
- Documentar con XML los mismos límites ya descriptos en los README.

Agregado en la revisión del 2026-10-19:

- `RunCmd`: une los argumentos sin comillas y no tiene timeout.
- `Bytes`: las sobrecargas con stream cierran el stream de quien llama, y `SetPaddingAndCipherModes` sigue cambiando el modo de todo el proceso para quien use `Bytes` directamente (`DsCryptographyService` ya no se ve afectado). Agregar sobrecargas públicas que reciban padding y modo por parámetro y marcar el setter `[Obsolete]`.
- `DataFileHttpUploader` (DS.Foundation):
  - Captura todas las excepciones, las escribe en consola, devuelve `""` y no verifica el código HTTP.
  - `UploadMultipartRaw` decodifica los bytes del archivo como texto, lo que corrompe los binarios.
- El README de WebApi dice que funciona en Blazor WebAssembly, pero `IWebApiAuthorizer.Authorize` es sincrónico y bloquea dentro de `SendAsync`, y `WebApiClient<T>` no tiene API async.
- `AddNHibernate` construye la `SessionFactory` al registrar, así que la aplicación no arranca si la base no está disponible. Construirla de forma diferida.
- `FluentMigratorUpdater`: fuerza `AddFluentMigratorConsole`, no descarta el `ServiceProvider` que crea, y `ScanInAllAssemblies` falla con `ReflectionTypeLoadException`.
- `AddFoundationServices`/`AddApplicationServices` registran clases abstractas y genéricas abiertas, y duplican registros si reciben dos veces el mismo ensamblado.
- `FolderResourceReader.GetStream` abre los archivos con acceso de escritura: falla con archivos de solo lectura y los bloquea.
- Licenciamiento: el ID de máquina depende en la práctica de la MAC del primer adaptador activo (`CPU0` es solo el fabricante) y cambia con VPN o Wi-Fi. Elegir el adaptador de forma determinista o usar otra fuente estable. Cambiar la fuente cambia los IDs existentes.
- Tests unitarios para Data (los `*DbManager` contra una base real), Licensing (generar y validar claves, entradas inválidas, vencimiento) y NHibernate, que hoy no tienen ninguno.

## Fase 7: seguridad

- `ApiKeyValidator` compara la API key con `==`: usar una comparación de tiempo constante.
- Menú de `DS.Foundation.WebApp`: `href` acepta URLs `javascript:`. Si los ítems vienen de una base editable, es XSS almacenado. Permitir solo URLs relativas, `http` y `https` (y cuidar lo mismo al dibujar `OnClick`).
- `UserHelper.IsInRole`/`IsInRoles` usan `ClaimsPrincipal.IsInRole`, que distingue mayúsculas y no separa el formato anterior `a|b`, mientras `UserHelper.Roles` sí lo hace. Documentar la diferencia o basarlos en `Roles` (cambio de comportamiento: se puede hacer en la rama actual con nota en el CHANGELOG).
- `Hash.Verify` no compara en tiempo constante. `Strings.CreatePassword(allowPunctuation: true)` solo puede agregar `/` como signo de puntuación.
- `UnidadAnfitrionaFactory.M` (la sal del ID de máquina) es un campo público estático modificable.
- Área JWT (solo por indicación explícita):
  - `JwtAuthenticationOptions.Validate()` no valida `ClockSkewSeconds` ni `TokenLifetimeMinutes`: un valor negativo hace que se rechace cualquier token sin ningún error visible.
  - Un `NameIdentifier` no numérico lanza `FormatException`, también dentro de `TryValidateAndCreateUserToken` y en el `UserToken` scoped de AspNetCore.
  - No hay tests para `ApiKeyAuthorizationFilter`, para el rechazo de algoritmos firmados distintos de HS256 (por ejemplo HS512) ni para el `UserToken` con requests anónimas. El rechazo de tokens sin firma (`alg: none`) ya está cubierto en `JwtBearerIntegrationTests`.

## Próxima versión mayor de cada paquete

- Eliminar los miembros marcados `[Obsolete]` (por ejemplo `FluentMigratorUpdater.ScanInExecutingAssembly` en `DS.Foundation.Data` 9.0.0, y `Cryptography.Encrypt256(string)`/`Decrypt256(string)` en `DS.Foundation` 9.0.0).
- Reducir la superficie pública: pasar a `internal` lo que los consumidores no necesitan.
- Candidatos a marcar `[Obsolete]` en la rama actual y quitar en la próxima versión mayor: `OmniLayerCookieService` y su extensión (siempre devuelven `""`), `IgnorarTemporalmenteSiFueDesensamblado` (su constructor siempre lanza excepción), `AutoTest` de Licensing y `UnidadAnfitrionaFactory.M`.

## Decisiones pendientes

- **Ofuscación.** Ningún paquete .NET puede hacerse no descompilable. Ya no se publican símbolos ni SourceLink; ofuscar dificulta la lectura pero puede romper código que usa reflexión (`AddFoundationServices`, serialización JSON).
- **CI.** No hay; los builds y la publicación son manuales.
- **Claves de licencia firmadas.** `ClaveDeActivacion.Generar` es público y la clave es una sustitución fija de caracteres, sin firma: cualquiera que tenga el paquete puede generar claves válidas. Opción: firmar con ECDsa, mantener la clave privada solo en la herramienta que emite las licencias y verificar con una clave pública embebida. Rompe el formato de las claves actuales: tipo nuevo junto al actual, el actual `[Obsolete]` y eliminado en la próxima versión mayor.
- **Cifrado autenticado en `DsCryptographyService`.** Usa el mismo IV en todos los cifrados (textos iguales dan el mismo resultado), no detecta modificaciones del texto cifrado, y `CreateHash` es SHA1 sin salt. Opción: métodos nuevos con IV aleatorio por mensaje y autenticación (por ejemplo AES-GCM), sin cambiar los actuales.
