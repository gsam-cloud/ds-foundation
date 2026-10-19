# Roadmap de DS.Foundation.*

Plan de evolución de las librerías según `AGENTS.md` y las reglas de `agents/`. Reemplaza a la auditoría del 2026-06-02.

Cada ítem se ejecuta como una unidad de trabajo con su propio commit, build y tests en verde, y la versión del paquete afectado actualizada según SemVer.

## Acciones manuales pendientes (fuera del alcance de los agentes)

- **Rotar las credenciales de los tests** (`DS.Foundation.Test/WebApiClientTests.cs`, `DS.Foundation.Test/appsettings.json`). El historial de git no se reescribe.
- **Cifrado:** desde DS.Foundation 8.4.0, `DsCryptographyService` recibe `IOptions<CryptographyOptions>`, que ya no tiene clave ni IV por defecto, y falla si la aplicación no los carga. Antes de actualizar cada aplicación que lo usa, cargar valores propios con `services.Configure<CryptographyOptions>(...)`. Los datos cifrados con la clave por defecto de la versión 8.3.2 (pública, compilada en un paquete de nuget.org) se descifran cargando temporalmente esa clave y se vuelven a cifrar con la propia.
- **JWT:** cualquier cambio se planifica aparte y solo por indicación explícita.

## Prioridad alta (revisión de código del 2026-10-19)

Corregir antes que el resto de las fases. Salvo que se indique, ninguna corrección rompe compatibilidad.

- **Fin de soporte de .NET 8 (10/11/2026).** Planificar el paso a .NET 10 de `DS.Foundation.Authentication.AspNetCore`, `DS.Foundation.WebApp`, el proyecto de tests y las dependencias `Microsoft.Extensions.*` 8.0.x. Cambiar el target framework rompe compatibilidad para consumidores en .NET 8: decidir si se multi-apunta durante la transición.
- **`Hash` no es thread-safe** (`Effortless/Hash.cs`): comparte una instancia de MD5/SHA1/SHA256/SHA384/SHA512 entre todos los hilos. `DsCryptographyService.CreateHash` usa la de SHA1, así que con requests concurrentes puede devolver hashes incorrectos o lanzar excepciones. Crear y descartar el algoritmo en cada llamada.
- **Path traversal al escribir archivos:** `DataFileHttpUploader.SaveToTemp` (DS.Foundation) y `HttpDataFileUploader.SaveToTemp` (WebApi) combinan la carpeta con `file.FileName` sin validarlo, y `FileSystemWebApiLogger` hace lo mismo con `TenantCode` y el endpoint. Usar `Path.GetFileName` y verificar que la ruta final quede dentro de la carpeta.
- **`BufferProductorConsumidor`:** `Poner` incrementa la posición antes de escribir el elemento y la verificación de "lleno" no es atómica, así que un consumidor puede leer un hueco vacío y dos productores pueden pisarse. Los contadores tampoco se reinician y desbordan después de 2³¹ inserciones. Usar un `lock`. El archivo se comparte con `DS.Foundation.NetFramework`: la corrección tiene que compilar en C# 7.3.
- **Licenciamiento: una clave mal escrita hace caer la aplicación.** El bucle `for (i <= 36)` de `EncriptadorAlfanumerico.cs:92` se sale de la tabla. También lanzan excepción las minúsculas, una cantidad de grupos distinta de 3, una aplicación no registrada (`KeyNotFoundException`) y un número de días fuera de rango. Normalizar la entrada y marcar la clave como `Invalida` en lugar de lanzar excepciones.
- **Licenciamiento: `CPUScanner` ejecuta código máquina** x86/x64 en memoria ejecutable sin verificar `VirtualAlloc`. En ARM64, o si un antivirus bloquea esa memoria, el proceso termina sin poder capturar el error. Verificar sistema operativo, arquitectura y puntero nulo, o reemplazar CPUID por un identificador estable.
- **WebApi: los tokens OAuth2 no vencen nunca.** El primer token queda cacheado en el contexto: no se usan `expires_in` ni el refresh token, y un login fallido cachea un token vacío. Guardar el vencimiento y volver a autorizar al vencer o al recibir 401.
- **WebApi: `WebApiOAuth2Authorizer` guarda usuario y contraseña en un campo compartido**, así que dos llamadas concurrentes a `Authorize` pueden mezclar credenciales. Usar variables locales.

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
- `Microsoft.IdentityModel.*`: `DS.Foundation.Authentication.AspNetCore` mezcla 8.2.1 con 7.1.2 (traída por JwtBearer 8.0.10). Microsoft exige que todos esos paquetes estén en la misma versión. Es área JWT: decidirlo junto con el paso a .NET 10.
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
- `AbstractDbManager`: parsea la connection string con `Split`, lo que falla con valores que contienen `=` o `;`. Usar `DbConnectionStringBuilder`.
- DbManagers: `Reset` interpola el nombre de la base en `DROP DATABASE`/`CREATE DATABASE`. Separar las operaciones administrativas de las de uso normal.
- Reemplazar `.GetAwaiter().GetResult()` y `Thread.Sleep` por código asíncrono donde haya I/O.
- Redactar datos sensibles (headers `Authorization`, cuerpos con credenciales) en los logs de `DS.Foundation.WebApi`.
- `AddMapsterTypeAdapters` no hace nada (el código está comentado). Marcarlo `[Obsolete]`.
- `AddNHibernate` solo carga los mapeos de su propio ensamblado y escribe el SQL en consola con PostgreSQL. Agregar una sobrecarga que reciba los ensamblados de mapeo.
- La vista del menú de `DS.Foundation.WebApp` no dibuja `SelectedClass` ni `OnClick`.
- `WebApiClient` agrega cada respuesta a `BagContainer` sin límite, y cada `WebApiConsumerContext` crea su propio `HttpClient`.
- Documentar con XML los mismos límites ya descriptos en los README.

Agregado en la revisión del 2026-10-19:

- `RunCmd`: redirige la salida de errores sin leerla (se cuelga cuando ese buffer se llena), lee `ExitCode` sin `WaitForExit()`, une los argumentos sin comillas y no tiene timeout.
- `Reset()` de PostgreSQL y SQL Server se conecta a la misma base que intenta borrar, y esos motores no lo permiten. Conectarse a `postgres` o `master`.
- `NHibernateEntity.GetHashCode` cambia cuando la entidad recibe `Id` (el cacheo está comentado), así que las entidades se pierden dentro de `HashSet`/`ISet`. Con `Id` nulo lanza `NullReferenceException`, igual que `AgnosticEntity`.
- `DateTimeRange.GetDateTimeRange` calcula los días con `(fin - inicio).Days`: de las 23:00 a la 01:00 del día siguiente devuelve un solo día.
- `Bytes`: el cifrado a archivo abre la salida con `FileMode.OpenOrCreate`, que no trunca, y las sobrecargas con stream cierran el stream de quien llama. El padding y el modo de cifrado son estáticos y globales: `SetPaddingAndCipherModes` afecta a todo el proceso, incluido `DsCryptographyService`. Agregar sobrecargas que los reciban por parámetro y marcar el setter `[Obsolete]`.
- `DatabaseAccessPointFactory` concatena los valores en la cadena de conexión: una contraseña con `;` o `=` la rompe. Usar el `DbConnectionStringBuilder` de cada motor. Además fija `TrustServerCertificate=True` para SQL Server: agregar una opción para controlarlo.
- WebApi:
  - `MemoryWebApiLogger` y `BagContainer` usan claves basadas en ticks que chocan, y el fallo convierte una request exitosa en excepción.
  - `Clone()` comparte un `Dictionary` que no es thread-safe.
  - `SlackNotifier` crea un `HttpClient` por intento sin descartarlo, y con el timeout por defecto (360 s) y 3 intentos puede bloquear un hilo cerca de 18 minutos.
  - Si el authorizer comparte contexto con `BagContainer["Authentication"]`, `SendAsync` y `Authorize` se llaman entre sí hasta un stack overflow.
- `DataFileHttpUploader` (DS.Foundation):
  - Captura todas las excepciones, las escribe en consola, devuelve `""` y no verifica el código HTTP.
  - `UploadMultipartRaw` decodifica los bytes del archivo como texto, lo que corrompe los binarios.
- El README de WebApi dice que funciona en Blazor WebAssembly, pero `IWebApiAuthorizer.Authorize` es sincrónico y bloquea dentro de `SendAsync`, y `WebApiClient<T>` no tiene API async.
- `AddNHibernate` construye la `SessionFactory` al registrar, así que la aplicación no arranca si la base no está disponible. Construirla de forma diferida.
- `FluentMigratorUpdater`: fuerza `AddFluentMigratorConsole`, no descarta el `ServiceProvider` que crea, y `ScanInAllAssemblies` falla con `ReflectionTypeLoadException`.
- `AddFoundationServices`/`AddApplicationServices` registran clases abstractas y genéricas abiertas, y duplican registros si reciben dos veces el mismo ensamblado.
- `FolderResourceReader.GetStream` abre los archivos con acceso de escritura: falla con archivos de solo lectura y los bloquea.
- Licenciamiento: el ID de máquina depende en la práctica de la MAC del primer adaptador activo (`CPU0` es solo el fabricante) y cambia con VPN o Wi-Fi. Elegir el adaptador de forma determinista o usar otra fuente estable. Cambiar la fuente cambia los IDs existentes.
- Tests unitarios para Data (cadenas de conexión, igualdad de entidades), Licensing (generar y validar claves, entradas inválidas, vencimiento) y NHibernate, que hoy no tienen ninguno.

## Fase 7: seguridad

- `ApiKeyValidator` compara la API key con `==`: usar una comparación de tiempo constante.
- Menú de `DS.Foundation.WebApp`: `href` acepta URLs `javascript:`. Si los ítems vienen de una base editable, es XSS almacenado. Permitir solo URLs relativas, `http` y `https` (y cuidar lo mismo al dibujar `OnClick`).
- `UserHelper.IsInRole`/`IsInRoles` usan `ClaimsPrincipal.IsInRole`, que distingue mayúsculas y no separa el formato anterior `a|b`, mientras `UserHelper.Roles` sí lo hace. Documentar la diferencia o basarlos en `Roles` (cambio de comportamiento: versión menor con nota en el CHANGELOG).
- `Hash.Verify` no compara en tiempo constante. `Strings.CreatePassword(allowPunctuation: true)` solo puede agregar `/` como signo de puntuación.
- `UnidadAnfitrionaFactory.M` (la sal del ID de máquina) es un campo público estático modificable.
- Área JWT (solo por indicación explícita):
  - `JwtAuthenticationOptions.Validate()` no valida `ClockSkewSeconds` ni `TokenLifetimeMinutes`: un valor negativo hace que se rechace cualquier token sin ningún error visible.
  - Un `NameIdentifier` no numérico lanza `FormatException`, también dentro de `TryValidateAndCreateUserToken` y en el `UserToken` scoped de AspNetCore.
  - No hay tests para `ApiKeyAuthorizationFilter`, para el rechazo de algoritmos distintos de HS256 (incluido `alg: none`) ni para el `UserToken` con requests anónimas.

## Próxima versión mayor de cada paquete

- Eliminar los miembros marcados `[Obsolete]` (por ejemplo `FluentMigratorUpdater.ScanInExecutingAssembly` en `DS.Foundation.Data` 9.0.0, y `Cryptography.Encrypt256(string)`/`Decrypt256(string)` en `DS.Foundation` 9.0.0).
- Reducir la superficie pública: pasar a `internal` lo que los consumidores no necesitan.
- Candidatos a marcar `[Obsolete]` en una versión menor y quitar en la mayor: `OmniLayerCookieService` y su extensión (siempre devuelven `""`), `IgnorarTemporalmenteSiFueDesensamblado` (su constructor siempre lanza excepción), `AutoTest` de Licensing y `UnidadAnfitrionaFactory.M`.

## Decisiones pendientes

- **Ofuscación.** Ningún paquete .NET puede hacerse no descompilable. Ya no se publican símbolos ni SourceLink; ofuscar dificulta la lectura pero puede romper código que usa reflexión (`AddFoundationServices`, serialización JSON).
- **CI.** No hay; los builds y la publicación son manuales.
- **Claves de licencia firmadas.** `ClaveDeActivacion.Generar` es público y la clave es una sustitución fija de caracteres, sin firma: cualquiera que tenga el paquete puede generar claves válidas. Opción: firmar con ECDsa, mantener la clave privada solo en la herramienta que emite las licencias y verificar con una clave pública embebida. Rompe el formato de las claves actuales: tipo nuevo junto al actual, el actual `[Obsolete]` y eliminado en la próxima versión mayor.
- **Cifrado autenticado en `DsCryptographyService`.** Usa el mismo IV en todos los cifrados (textos iguales dan el mismo resultado), no detecta modificaciones del texto cifrado, y `CreateHash` es SHA1 sin salt. Opción: métodos nuevos con IV aleatorio por mensaje y autenticación (por ejemplo AES-GCM), sin cambiar los actuales.
- **Versión 8.4.0 y SemVer.** 8.4.0 cambió el constructor de `DsCryptographyService` y quitó los valores por defecto de `CryptographyOptions`, algo que SemVer reserva para una versión mayor. Fue una excepción deliberada por seguridad y está marcada como "Cambio incompatible" en el CHANGELOG. Definir si estas excepciones se aceptan como regla.
