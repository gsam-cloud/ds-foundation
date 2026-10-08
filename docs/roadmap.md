# Roadmap de DS.Foundation.*

Plan de evolución de las librerías según `AGENTS.md` y las reglas de `agents/`. Reemplaza a la auditoría del 2026-06-02.

Cada ítem se ejecuta como una unidad de trabajo con su propio commit, build y tests en verde, y la versión del paquete afectado actualizada según SemVer.

## Acciones manuales pendientes (fuera del alcance de los agentes)

- **Revocar las credenciales de `src/DS.Foundation/push.sh`.** El script tiene en texto plano la API key de nuget.org y un token del registro NuGet de Gitea, y ambos están en el historial de git. Revocarlos, generar nuevos y pasarlos al script por variables de entorno.
- **Rotar las credenciales de los tests** (`DS.Foundation.Test/WebApiClientTests.cs`, `DS.Foundation.Test/appsettings.json`). El historial de git no se reescribe.
- **Cifrado:** `DsCryptographyService` siempre usa la clave e IV fijos de `CryptographyOptions`, que son públicos porque están compilados en un paquete de nuget.org. Hay datos cifrados con ellos.
- **Cifrado (`Cryptography` estática):** `Encrypt256`/`Decrypt256` tienen otra clave e IV fijos en el código y además fallan siempre con `CryptographicException` (configuran TripleDES con un tamaño de bloque inválido). Decidir si se eliminan en la próxima versión mayor.
- **JWT:** cualquier cambio se planifica aparte y solo por indicación explícita.

## Fase 1: documentación empaquetada (completa, pendiente de publicar)

Cada paquete publica `README.md`, XML docs, `PublicAPI.Shipped.txt` y `CHANGELOG.md`.

- [x] `agents/` con las reglas del repositorio.
- [x] `Directory.Build.props` y `Directory.Build.targets`: XML docs, empaquetado de los 4 archivos (el pack falla si falta alguno), sin SourceLink ni símbolos.
- [x] Línea base de `PublicAPI.Shipped.txt` y analizador con RS0016/RS0017 como error.
- [x] `CHANGELOG.md` por paquete, reconstruido desde el historial; el `CHANGELOG.md` raíz es un índice.
- [x] README por paquete con estructura común.
- [ ] Publicar las versiones de parche (DS.Foundation, Authentication y AspNetCore 8.3.3; Data 8.4.0, que marca `ScanInExecutingAssembly` como obsoleto; el resto 8.3.2). `DS.Foundation` debe publicarse antes o junto con los paquetes que dependen de él.

## Fase 2: XML docs completos

Quitar la supresión de CS1591 paquete por paquete a medida que se documenta.

1. `DS.Foundation`
2. `DS.Foundation.Authentication` y `DS.Foundation.Authentication.AspNetCore` (solo documentación en la parte JWT)
3. `DS.Foundation.Data`, `DS.Foundation.WebApi`
4. `DS.Foundation.NHibernate`, `DS.Foundation.WebApp`, `DS.Foundation.Licensing`, `DS.Foundation.Automation`

## Fase 3: build centralizado

- `Directory.Packages.props` con las versiones de dependencias centralizadas, sin cambiar ninguna versión.
- `global.json` para fijar el SDK.
- `DS.Foundation.WebApp` referencia `DS.Foundation` 8.2.6 como paquete en vez de como proyecto; alinearlo con el resto.

## Fase 4: limpieza

- Eliminar `DS.Foundation.Authentication.NetFramework` (placeholder vacío).
- Dar de baja `DS.Foundation.Data.FluentMigrator` (sin código, fuera de la solución, referencia FluentMigrator 5.0.0 mientras `DS.Foundation.Data` usa 6.2.0). Decidir si se depreca en nuget.org.
- Mover a la categoría `Integration` los tests que usan credenciales reales, leyéndolas de user secrets o variables de entorno.
- `push.sh`: leer las credenciales de variables de entorno.

## Fase 5: convenciones de librería

- Alternativas basadas en `Action<TOptions>` para los miembros que leen `IConfiguration` (`ApiKeyValidator`, `SystemDateTimeProviderService`), marcando los actuales `[Obsolete]`.
- `ILogger<T>` en paralelo a los loggers propios de `DS.Foundation.WebApi`.
- Soporte de `TimeProvider` en paralelo a `SystemDateTimeProviderService`.

## Fase 6: calidad y robustez

- `WebApiClient`: dejar de ocultar errores de transporte y validar la respuesta antes de deserializar.
- `MySqlDbManager.ListDatabases`: escribe los nombres en consola y devuelve siempre una lista vacía.
- `AbstractDbManager`: parsea la connection string con `Split`, lo que falla con valores que contienen `=` o `;`. Usar `DbConnectionStringBuilder`.
- DbManagers: `Reset` interpola el nombre de la base en `DROP DATABASE`/`CREATE DATABASE`. Separar las operaciones administrativas de las de uso normal.
- Reemplazar `.GetAwaiter().GetResult()` y `Thread.Sleep` por código asíncrono donde haya I/O.
- Redactar datos sensibles (headers `Authorization`, cuerpos con credenciales) en los logs de `DS.Foundation.WebApi`.
- `SystemDateTimeProviderService`: lanza `NullReferenceException` si falta `System:Date`; dar un mensaje claro o un valor por defecto.
- `DateTimeRange.GetThisWeekDateTimeRange`: el comentario dice que la semana empieza el lunes, pero empieza el domingo. Definir el comportamiento correcto (cambiarlo es incompatible).
- `AddMapsterTypeAdapters` no hace nada (el código está comentado). Marcarlo `[Obsolete]`.
- `AddNHibernate` solo carga los mapeos de su propio ensamblado y escribe el SQL en consola con PostgreSQL. Agregar una sobrecarga que reciba los ensamblados de mapeo.
- `AddWebAppMainMenu` no registra `IHttpContextAccessor`, y la vista del menú no dibuja `SelectedClass`. El menú compara roles claim por claim, pero el JWT de `DS.Foundation.Authentication` emite los roles en un solo claim separado por `|`.
- `WebApiClient` agrega cada respuesta a `BagContainer` sin límite, y cada `WebApiConsumerContext` crea su propio `HttpClient`.
- Documentar con XML los mismos límites ya descriptos en los README.

## Próxima versión mayor de cada paquete

- Eliminar los miembros marcados `[Obsolete]` (por ejemplo `FluentMigratorUpdater.ScanInExecutingAssembly` en `DS.Foundation.Data` 9.0.0).
- Reducir la superficie pública: pasar a `internal` lo que los consumidores no necesitan.

## Decisiones pendientes

- **Ofuscación.** Ningún paquete .NET puede hacerse no descompilable. Ya no se publican símbolos ni SourceLink; ofuscar dificulta la lectura pero puede romper código que usa reflexión (`AddFoundationServices`, serialización JSON).
- **CI.** No hay; los builds y la publicación son manuales.
