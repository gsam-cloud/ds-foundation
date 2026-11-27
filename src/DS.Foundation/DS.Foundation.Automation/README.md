# DS.Foundation.Automation

Contratos (DTO) compartidos entre el servicio que programa tareas de automatización y el servicio que las ejecuta: qué tareas correr, contra qué conexiones HTTP y con qué resultado. No incluye un motor de ejecución.

- Target framework: `netstandard2.0`.
- Sin dependencias.

## Instalación

```xml
<PackageReference Include="DS.Foundation.Automation" Version="9.0.2" />
```

## Registro

No registra servicios.

## Configuración

No tiene opciones.

## Uso

```csharp
using DS.Foundation.Automation.Contracts;
using DS.Foundation.Automation.Contracts.TaskExecutionTrigger;

var trigger = new TaskExecutionTriggerContract
{
    TenantCode = "ACME",
    TasksCodes = new List<string> { "SYNC-PEDIDOS" },
    Connections =
    {
        new TaskExecutionConnectionContract { Id = 1, Code = "ERP", BaseUrl = "https://erp.ejemplo.com", AuthType = "Bearer" },
    },
    Tasks =
    {
        new TaskExecutionTaskContract { Id = 10, Code = "SYNC-PEDIDOS", ConnectionId = 1, RequestMethod = "POST", RequestEndpoint = "/api/sync" },
    },
};

var resultado = new TaskExecutionResultContract { TenantCode = "ACME", Success = true, Message = "OK" };
```

| Contrato | Propiedades |
|---|---|
| `TaskExecutionTriggerContract` | `TenantCode`, `TasksCodes`, `Connections`, `Tasks` |
| `TaskExecutionConnectionContract` | `Id`, `Code`, `Name`, `BaseUrl`, `AuthBaseUrl`, `AuthType`, `AuthKey`, `AuthValue`, `AuthUsername`, `AuthPassword` |
| `TaskExecutionTaskContract` | `Id`, `Code`, `Name`, `ConnectionId`, `RequestMethod`, `RequestEndpoint`, `RequestArguments`, `RequestBody` |
| `TaskExecutionResultContract` | `TenantCode`, `Success`, `Message` |

Las colecciones se inicializan vacías y los `string` con `""`.

## Errores frecuentes

No aplica: son clases de datos sin lógica.

## Qué no hacer

- No registrar ni guardar en logs un `TaskExecutionConnectionContract` completo: `AuthValue` y `AuthPassword` llevan credenciales.

## Cambios

Ver [CHANGELOG.md](CHANGELOG.md).
