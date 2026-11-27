# Changelog - DS.Foundation.WebApi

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

### Cambiado

- La versión sube a 9.0.1 para alinearse con el resto de los paquetes `DS.Foundation.*`. Sin cambios de código ni de API pública.

## 9.0.0 - 2026-11-15

### Cambiado

- Versión alineada a la familia 9.0.0; dependencia `DS.Foundation` 9.0.0. Sin cambios de API pública.

## 8.4.4 - 2026-11-15

### Cambiado

- La dependencia pasa a `DS.Foundation` 8.4.4. Sin cambios de código ni de API pública.
- La versión sube a 8.4.4 para alinearse con el resto de los paquetes `DS.Foundation.*`.

## 8.4.3 - 2026-11-15

### Cambiado

- Los métodos HTTP sincrónicos públicos (`Send`, `SendAsJson`, `Execute`, `SendMessage`, `HttpDataFileUploader.Send`, `IHttpClient.Send`) quedan marcados `[Obsolete]`; la alternativa es la variante `*Async`. En hosts con `SynchronizationContext` (por ejemplo ASP.NET clásico o UI), los métodos sincrónicos pueden provocar deadlocks.
- `WebApiClient<TResponse>` expone `ExecuteAsync` y sobrescribe `SendAsJsonAsync` con el pipeline de deserialización y hooks del cliente.
- `WebApiConsumer<T>.SendAsJsonAsync(endpoint, ...)` y `HttpDataFileUploader.SendAsync`.
- `ISystemNotifier.SendMessageAsync` en la interfaz (implementado por `SlackNotifier`).

### Documentación

- El README ya documenta el uso de métodos asincrónicos en la sección «Qué no hacer».

## 8.4.2 - 2026-11-15

### Documentación

- Se consolidan en `PublicAPI.Shipped.txt` los miembros introducidos en 8.4.1 (`ExpiresAt`, `TimeProvider`, `SendMessageAsync`, `TimeoutSeconds`). Sin cambios de código.

## 8.4.1 - 2026-10-19

### Cambiado

- La dependencia pasa a `DS.Foundation` 8.4.1.

### Agregado

- `WebApiAuthData.ExpiresAt` y `WebApiAuthorization.ExpiresAt`: instante UTC en que vence el token.
- `WebApiConsumerContext.TimeProvider`: reloj para calcular y verificar el vencimiento (por defecto, `TimeProvider.System`). Nueva dependencia: `Microsoft.Bcl.TimeProvider`.
- `SlackNotifier.SendMessageAsync(mensaje, cancellationToken)` y `SlackOptions.TimeoutSeconds` (límite por intento, 10 segundos por defecto).

### Corregido

- Los tokens obtenidos con `Authentication` ya no quedan en caché para siempre: se renuevan 30 segundos antes de `ExpiresAt`. `WebApiOAuth2Authorizer` calcula `ExpiresAt` desde `expires_in` y devuelve el `refresh_token`.
- Un login fallido ya no guarda un token vacío: el request sale sin autorización y el siguiente vuelve a intentar el login.
- `WebApiOAuth2Authorizer` ya no guarda usuario y contraseña en un campo compartido: se puede usar desde varios hilos.
- Un autorizador que comparte el contexto con el consumidor ya no provoca una recursión infinita (`StackOverflowException`).
- `MemoryWebApiLogger` ya no falla con claves duplicadas cuando dos eventos llegan en el mismo tick y admite llamadas concurrentes.
- `WebApiClient` ya no falla al guardar en `BagContainer` dos respuestas del mismo endpoint en el mismo tick. Las escrituras de la biblioteca en `BagContainer` se sincronizan.
- Una excepción del `IWebApiLogger` ya no hace fallar el request.
- `WebApiClientContext.Clone()` copia `BagContainer` en lugar de compartirlo y continúa la numeración de `SR-`/`DT-`, así que el clon se puede usar desde otro hilo.
- `SlackNotifier` reutiliza un único `HttpClient` en lugar de crear uno por intento sin liberarlo, espera entre intentos sin bloquear el hilo (`SendMessageAsync`) y limita cada intento a `TimeoutSeconds`: antes un mensaje podía bloquear hasta 18 minutos (360 s × 3 intentos).
- Con `Authentication` y sin `Authorizer`, el request lanza `InvalidOperationException` con un mensaje claro en lugar de `NullReferenceException`.

## 8.4.0 - 2026-10-19

### Cambiado

- La dependencia pasa a `DS.Foundation` 8.4.0. Revisar su changelog: `DsCryptographyService` exige que la aplicación cargue `CryptographyOptions` (falla si faltan la clave o el IV), la semana de `DateTimeRange` empieza el lunes y `BufferProductorConsumidor.Sacar` devuelve lotes de `k` elementos.
- La versión sube a 8.4.0 para alinearse con el resto de los paquetes `DS.Foundation.*`. Sin cambios de código ni de API pública.

### Documentación

- El paquete incluye la documentación XML (`lib/netstandard2.0/DS.Foundation.WebApi.xml`), este `CHANGELOG.md`, `PublicAPI.Shipped.txt` con la API pública y un `README.md` reorganizado.
- Los metadatos del paquete ya no incluyen la URL ni el commit del repositorio de origen.
- La versión 8.3.2 no se publicó: su contenido está incluido en esta versión.

## 8.3.1 - 2026-05-31

- Mantenimiento: alineación de versiones con la familia 8.3.

## Historial anterior

Reconstruido desde el historial de git. Las versiones que solo actualizaban el número de versión o dependencias se agrupan como mantenimiento.

### 8.2.x

- 8.2.5 (2025-12-23): `SlackNotifier` y `SlackOptions`.
- 8.2.4 (2025-10-05): mejoras en `FileSystemWebApiLogger`.
- 8.2.2 (2025-09-19): timeout configurable del `HttpClient` (`WebApiConsumerContext(timeout)`).
- 8.2.0 (2025-06-22): el paquete pasa a `netstandard2.0`.

### 8.1.x

- 8.1.28 (2025-06-06): `WebApiConsumer` se renombra a `WebApiConsumerBase` (la clase `WebApiConsumer` hereda de ella).
- 8.1.27 (2025-05-08): `GetLastSendRecord` y `GetLastDataRecord`.
- 8.1.26 (2025-04-15): `HttpDataFileUploader`.
- 8.1.23 (2025-02-27): `ResponseContractExtensions.FillWithAppEvent`.
- 8.1.21 - 8.1.22 (2025-02-10): datos de autenticación en `BagContainer`, `DataRecord` y `SendRecord`.
- 8.1.20 (2025-02-07): `WebApiOAuth2Authorizer`.
- 8.1.17 - 8.1.19 (2025-01): `WebApiConsumer<T>` con `SendAsJson` y `SendAsJsonAsync`; encabezado de autorización.
- 8.1.16 (2024-12-31): `IHttpClient` para usar la librería en Blazor WebAssembly.
- 8.1.15 (2024-12-30): se elimina la dependencia de Newtonsoft.Json.
- 8.1.12 - 8.1.13 (2024-12): `MemoryWebApiLogger`; `WebApiClient` registra en el logger del contexto.
- 8.1.10 - 8.1.11 (2024-12): tipo de contenido configurable y `SetContent` virtual.
- 8.1.8 (2024-09-26): `WebApiClient` puede heredarse para deserializar distintos DTO.
- 8.1.5 - 8.1.7 (2024-09): `WebApiBearerAuthorizer` con endpoint propio, `IWebApiAuthorizer` en el contexto, claves únicas en `BagContainer`.
- 8.1.4 (2024-09-22): `ExtractContract`.
- 8.1.0 (2024-07-16): se eliminan las referencias a RestSharp.

### 8.0.x

- 8.0.6 (2024-03-20): completar la respuesta desde un evento de error.
- 8.0.1 - 8.0.8 (2024): migración a .NET 8 y mantenimiento.
