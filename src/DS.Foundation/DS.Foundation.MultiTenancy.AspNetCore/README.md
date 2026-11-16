# DS.Foundation.MultiTenancy.AspNetCore

Registra `ITenantContext` leyendo `ClaimTypes.GroupSid` o `UserToken.TenantCode` tras JWT Bearer.

## Instalación

```xml
<PackageReference Include="DS.Foundation.MultiTenancy.AspNetCore" Version="9.0.0" />
```

## Registro

```csharp
using DS.Foundation.MultiTenancy.AspNetCore;

builder.Services.AddJwtBearerAuthentication(builder.Configuration);
builder.Services.AddMultiTenancy(options =>
{
    options.TenantCodePattern = "^[A-Z][A-Z0-9_]{0,62}$";   // valor por defecto
});
```

`AddMultiTenancy` registra `ITenantContext` como **scoped**. El tenant sale de `UserToken.TenantCode` si el token está registrado en DI; si no, de `ClaimTypes.GroupSid`. El código se recorta y pasa a mayúsculas, y se valida con `TenantCodePattern`.

| Situación | Resultado |
|---|---|
| Sin tenant (`GroupSid` vacío) | `TenantMissingException` |
| Código con formato inválido | `InvalidTenantCodeException` |
| Sin request HTTP activo | `InvalidOperationException` |

## Cambios

Ver [CHANGELOG.md](CHANGELOG.md).