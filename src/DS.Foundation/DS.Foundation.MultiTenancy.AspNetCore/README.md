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
builder.Services.AddMultiTenancy(options => { });
```

## Cambios

Ver [CHANGELOG.md](CHANGELOG.md).