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

## Cambios

Ver [CHANGELOG.md](CHANGELOG.md).