# DS.Foundation.MultiTenancy

Resuelve el `tenant_code` del request (Etapa A). No incluye catálogo, pool/silo ni conexión por tenant.

## Instalación

```xml
<PackageReference Include="DS.Foundation.MultiTenancy" Version="9.0.0" />
```

En ASP.NET Core use `DS.Foundation.MultiTenancy.AspNetCore`.

## Uso

```csharp
using DS.Foundation.MultiTenancy;

public class OrderService
{
    readonly ITenantContext tenant;

    public OrderService(ITenantContext tenant) => this.tenant = tenant;

    public string GetTenant() => tenant.TenantCode;
}
```

## Validación del tenant

`TenantCodeResolver.Resolve` recorta, pasa a mayúsculas y valida el código con `TenantContextOptions.TenantCodePattern` (por defecto `^[A-Z][A-Z0-9_]{0,62}$`).

| Situación | Resultado |
|---|---|
| Código válido | Se devuelve en mayúsculas |
| Código vacío o solo espacios | `TenantMissingException` |
| No coincide con el patrón | `InvalidTenantCodeException` |
| `options` nulo | `ArgumentNullException` |

## Etapa B

`ITenantCatalogClient` e `ITenantConnectionProvider` están reservados para la Etapa B (catálogo `ds-security`, pool/silo y conexión por tenant). En la Etapa A no tienen implementación.

## Cambios

Ver [CHANGELOG.md](CHANGELOG.md).