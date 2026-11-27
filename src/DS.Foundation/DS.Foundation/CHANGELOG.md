# Changelog - DS.Foundation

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

### Corregido

- `UuidV7` completa los 62 bits aleatorios con `RandomNumberGenerator`. Antes usaba un contador con semilla `Environment.TickCount`, que podía repetir el mismo identificador en dos procesos del mismo host.

### Documentación

- README: sección de identificadores UUIDv7.

## 9.0.0 - 2026-11-15

### Agregado

- `UuidV7`: generador UUID versión 7 (RFC 9562) para `netstandard2.0`.

## 8.4.4 - 2026-11-15

### Cambiado

- La versión sube a 8.4.4 para alinearse con el resto de los paquetes `DS.Foundation.*`. Sin cambios de código ni de API pública.

## 8.4.1 - 2026-10-19

### Corregido

- `BufferProductorConsumidor` es seguro con varios productores y consumidores a la vez. Antes un consumidor podía leer un elemento todavía no escrito, dos productores podían pisarse, y los contadores desbordaban después de 2³¹ inserciones. La capacidad sigue siendo n - 1 elementos.
- `RunCmd.Execute` ya no se cuelga cuando el programa escribe mucho en la salida de errores (ahora se lee y se descarta), y espera a que el programa termine antes de devolver el código de salida.
- `DateTimeRange.GetDateTimeRange` cuenta los días entre las fechas sin tener en cuenta la hora: de las 23:00 de un día a la 01:00 del siguiente devuelve los dos días, no uno.
- `Bytes.Encrypt` y `Bytes.Decrypt` hacia un archivo reemplazan el archivo existente. Antes, si ya existía y era más largo, quedaban sus bytes viejos al final.
- `DsCryptographyService` siempre cifra con ISO10126 y CBC: `Bytes.SetPaddingAndCipherModes` ya no lo afecta. Sin cambios para quien no llama a ese método. `Bytes` lee el padding y el modo como un par, así que un cambio concurrente ya no puede dejar una combinación mezclada.

## 8.4.0 - 2026-10-19

### Agregado

- `Cryptography.Encrypt256(text, key, iv)` y `Cryptography.Decrypt256(text, key, iv)`: TripleDES (bloques de 64 bits, CBC, PKCS7) con una clave de 16 o 24 bytes y un IV de 8 bytes que aporta quien llama. El nombre conserva "256" por compatibilidad.
- `CryptographyOptions.SectionName` (`"System:Cryptography"`): sección sugerida para enlazar `CryptographyOptions`.
- Dependencia de `Microsoft.Extensions.Options` 8.0.2. `AddFoundationServices` llama a `AddOptions()`.

### Seguridad

- **Cambio incompatible:** `DsCryptographyService` ya no cifra con una clave y un IV por defecto, que eran públicos porque estaban compilados en el paquete.
  - El constructor pasa de `DsCryptographyService(IConfiguration)` a `DsCryptographyService(IOptions<CryptographyOptions>)`.
  - `CryptographyOptions.Key` e `InitializationVector` ya no tienen valor por defecto (son `null`).
  - La aplicación debe cargar `Key` (32 bytes) e `InitializationVector` (16 bytes), en hexadecimal, por ejemplo con `services.Configure<CryptographyOptions>(configuration.GetSection(CryptographyOptions.SectionName))`.
  - Si falta alguno, está vacío, no es hexadecimal o no tiene el largo correcto, el constructor lanza `InvalidOperationException` indicando la propiedad. Si las opciones son nulas, lanza `ArgumentNullException`.
  - Las aplicaciones que resuelven el servicio deben cargar `CryptographyOptions` antes de actualizar.
- Para seguir descifrando datos cifrados con versiones anteriores, cargar temporalmente la clave y el IV que traía `CryptographyOptions` en la versión 8.3.2, y después descifrar esos datos y volver a cifrarlos con una clave propia.

### Cambiado

- `DateTimeRange.GetThisWeekDateTimeRange()` devuelve la semana de lunes 00:00:00 a domingo 23:59:59, como decía su documentación. Antes empezaba el domingo.
- `BufferProductorConsumidor.Sacar()` devuelve un lote de exactamente `k` elementos (el valor del constructor) cuando hay al menos `k`, y un arreglo vacío si hay menos. Antes devolvía todos los elementos y solo cuando había más de `k`.

### Obsoleto

- `Cryptography.Encrypt256(string)` y `Cryptography.Decrypt256(string)`: no tienen clave y lanzan `NotSupportedException`. Antes fallaban siempre con `CryptographicException`. Se quitan en la próxima versión mayor.

### Corregido

- `SystemDateTimeProviderService` ya no lanza `NullReferenceException` si falta `System:Date` (o si la configuración es `null`): usa la fecha actual.
- `Cryptography` ya no tiene una clave ni un IV escritos en el código.

### Documentación

- El paquete incluye la documentación XML (`lib/netstandard2.0/DS.Foundation.xml`), este `CHANGELOG.md`, `PublicAPI.Shipped.txt` con la API pública y un `README.md` reorganizado.
- Los metadatos del paquete ya no incluyen la URL ni el commit del repositorio de origen.
- La versión 8.3.3 no se publicó: su contenido está incluido en esta versión.

## Historial anterior

Reconstruido desde el historial de git. Las versiones que solo actualizaban el número de versión o dependencias se agrupan como mantenimiento.

### 8.3.x

- 8.3.2 (2026-06-10): mantenimiento.
- 8.3.1 (2026-05-31): alineación de versiones con la familia 8.3.

### 8.2.x

- 8.2.9 (2026-05-28): `ApplicationOptions.DataStore`.
- 8.2.8 (2026-05-28): `ApplicationOptions.Settings` (`SettingOptions`).
- 8.2.7 (2026-05-18): `SystemOptions`, `SchedulerOptions`, `ServiceOptions`.
- 8.2.6 (2026-01-07): actualización de los componentes de extensibilidad (`Sistema`, `Subsistema`, `Modulo`, `Submodulo`).
- 8.2.4 (2025-10-02): `DataStoreOptions.Timeout`.
- 8.2.3 (2025-09-19): configuración de timeout para `HttpClient`.
- 8.2.2 (2025-08-18): utilidades criptográficas Effortless (`Bytes`, `Hash`, `Strings`).
- 8.2.1 (2025-06-25): corrección de la conversión de texto a hexadecimal (`StringCodeConverter`).
- 8.2.0 (2025-06-22): el paquete pasa a `netstandard2.0`.

### 8.1.x

- 8.1.26 (2025-04-15): soporte para `HttpDataFileUploader` (paquete WebApi).
- 8.1.12 (2025-03-06): `DataStoreOptions.Security` con datos de acceso por tipo de autenticación.
- 8.1.11 (2025-02-26): `AppEvent` y `AppEventFactory` se mueven a `DS.Foundation.Security`.
- 8.1.10 (2025-02-25): `UserMessageSourceBase`.
- 8.1.9 (2025-02-19): `SmartQueue<T>`.
- 8.1.6 - 8.1.7 (2025-02): integración de datos (`DataLaneService`, `DataTaskService`, `DataStepService`, `DataFile`).
- 8.1.4 (2025-01-02): `RunCmd`.
- 8.1.3 (2024-12-30): se elimina la dependencia de Newtonsoft.Json.
- 8.1.2 (2024-10-11): actualización de dependencias con vulnerabilidades.
- 8.1.1 (2024-08-02): un `AppEvent` puede completar un contrato de respuesta.
- 8.1.0 (2024-07-16): se eliminan las referencias a RestSharp.

### 8.0.x

- 8.0.14 (2024-04-29): `AddMapsterTypeAdapters`.
- 8.0.11 (2024-03-20): `AddApplicationServices` con ensamblados indicados por `IServiceRepository`.
- 8.0.9 (2024-03-07): `IServiceRepository` y `AddFoundationServices` para registrar servicios con alcance (scoped).
- 8.0.1 - 8.0.7 (2024-02/03): migración a .NET 8 y mantenimiento.

### 6.0.x

- 6.0.2 - 6.0.32 (2023): primeras versiones públicas: contratos de request/response, `SearchContract`, reflexión, entidades ORM, cliente WebApi, `WebApiOptions`.
