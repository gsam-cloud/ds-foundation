# ds-foundation

Librerías fundacionales `DS.Foundation.*` para aplicaciones web y microservicios .NET. Se publican como paquetes NuGet independientes.

## Paquetes

| Paquete | Target | Versión | Para qué sirve |
|---|---|---|---|
| [DS.Foundation](src/DS.Foundation/DS.Foundation/README.md) | netstandard2.0 | 9.0.0 | Opciones compartidas, registro de servicios, mensajes de usuario, integración de datos, utilidades, identificadores UUIDv7 |
| [DS.Foundation.Authentication](src/DS.Foundation/DS.Foundation.Authentication/README.md) | netstandard2.0 | 9.0.0 | Emisión y validación de JWT, `UserToken` (`UserId` como `Guid`, roles por aplicación), API keys |
| [DS.Foundation.Authentication.AspNetCore](src/DS.Foundation/DS.Foundation.Authentication.AspNetCore/README.md) | net8.0 | 9.0.0 | JwtBearer y filtro de API key para ASP.NET Core |
| [DS.Foundation.Data](src/DS.Foundation/DS.Foundation.Data/README.md) | netstandard2.0 | 9.0.0 | Puntos de acceso a bases de datos (SQL Server y PostgreSQL), migraciones FluentMigrator, entidades base |
| [DS.Foundation.MultiTenancy](src/DS.Foundation/DS.Foundation.MultiTenancy/README.md) | netstandard2.0 | 9.0.0 | Resolución y validación de `tenant_code` (`ITenantContext`); Etapa A sin catálogo ni pool/silo |
| [DS.Foundation.MultiTenancy.AspNetCore](src/DS.Foundation/DS.Foundation.MultiTenancy.AspNetCore/README.md) | net8.0 | 9.0.0 | `AddMultiTenancy`: tenant desde `GroupSid` / `UserToken` |
| [DS.Foundation.NHibernate](src/DS.Foundation/DS.Foundation.NHibernate/README.md) | netstandard2.0 | 9.0.0 | Registro de NHibernate en DI |
| [DS.Foundation.WebApi](src/DS.Foundation/DS.Foundation.WebApi/README.md) | netstandard2.0 | 9.0.0 | Cliente HTTP, contratos request/response, notificaciones a Slack |
| [DS.Foundation.WebApp](src/DS.Foundation/DS.Foundation.WebApp/README.md) | net8.0 | 9.0.0 | Menú principal para ASP.NET Core MVC, filtrado por roles generales y de aplicación |
| [DS.Foundation.Licensing](src/DS.Foundation/DS.Foundation.Licensing/README.md) | netstandard2.0 | 9.0.0 | Licenciamiento on-premise por hardware (solo Windows) |
| [DS.Foundation.Automation](src/DS.Foundation/DS.Foundation.Automation/README.md) | netstandard2.0 | 9.0.0 | Contratos para disparar tareas de automatización |

Cada paquete incluye en el `.nupkg`:

- `README.md`;
- `CHANGELOG.md`;
- `PublicAPI.Shipped.txt`, con la API pública completa;
- la documentación XML, junto al ensamblado.

Los proyectos `DS.Foundation.NetFramework` y `DS.Foundation.Authentication.NetFramework` (.NET Framework) no se publican y no reciben cambios.

## Cambios

Ver [CHANGELOG.md](CHANGELOG.md), que enlaza el changelog de cada paquete.

## Desarrollo

```bash
dotnet build src/DS.Foundation/DS.Foundation.sln -c Release
dotnet test src/DS.Foundation/DS.Foundation.sln -c Release --filter "Category!=Integration"
```

- Las reglas para agentes de IA y para desarrolladores están en [AGENTS.md](AGENTS.md) y en la carpeta [agents/](agents/).
- El plan de mejoras está en [docs/roadmap.md](docs/roadmap.md).
