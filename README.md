# ds-foundation

Librerías fundacionales `DS.Foundation.*` para aplicaciones web y microservicios .NET. Se publican como paquetes NuGet independientes.

## Paquetes

| Paquete | Target | Versión | Para qué sirve |
|---|---|---|---|
| [DS.Foundation](src/DS.Foundation/DS.Foundation/README.md) | netstandard2.0 | 8.4.1 | Opciones compartidas, registro de servicios, mensajes de usuario, integración de datos, utilidades |
| [DS.Foundation.Authentication](src/DS.Foundation/DS.Foundation.Authentication/README.md) | netstandard2.0 | 8.4.0 | Emisión y validación de JWT, `UserToken` (con roles por aplicación), API keys |
| [DS.Foundation.Authentication.AspNetCore](src/DS.Foundation/DS.Foundation.Authentication.AspNetCore/README.md) | net8.0 | 8.4.1 | JwtBearer y filtro de API key para ASP.NET Core |
| [DS.Foundation.Data](src/DS.Foundation/DS.Foundation.Data/README.md) | netstandard2.0 | 8.4.1 | Puntos de acceso a bases de datos, migraciones FluentMigrator, entidades base |
| [DS.Foundation.NHibernate](src/DS.Foundation/DS.Foundation.NHibernate/README.md) | netstandard2.0 | 8.4.0 | Registro de NHibernate en DI |
| [DS.Foundation.WebApi](src/DS.Foundation/DS.Foundation.WebApi/README.md) | netstandard2.0 | 8.4.1 | Cliente HTTP, contratos request/response, notificaciones a Slack |
| [DS.Foundation.WebApp](src/DS.Foundation/DS.Foundation.WebApp/README.md) | net8.0 | 8.4.0 | Menú principal para ASP.NET Core MVC, filtrado por roles generales y de aplicación |
| [DS.Foundation.Licensing](src/DS.Foundation/DS.Foundation.Licensing/README.md) | netstandard2.0 | 8.4.0 | Licenciamiento on-premise por hardware (solo Windows) |
| [DS.Foundation.Automation](src/DS.Foundation/DS.Foundation.Automation/README.md) | netstandard2.0 | 8.4.0 | Contratos para disparar tareas de automatización |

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

## Publicación (nuget.org)

La rama `v8.5.0` publica versiones `8.5.x` (versionado branch-pinned; cada paquete lleva su propio patch en el `.csproj`).

En **GitHub** (`gsam-cloud/ds-foundation`), cada push a `v8.5.0` dispara [.github/workflows/publish-nuget.yml](.github/workflows/publish-nuget.yml): build Release, tests unitarios y push de los nueve paquetes activos a nuget.org.

**Secret requerido** (Settings → Secrets and variables → Actions):

| Nombre | Valor |
|---|---|
| `NUGET_ORG_API_KEY` | API key de [nuget.org](https://www.nuget.org/) con permiso de **Push** en los paquetes `DS.Foundation.*` |

Sin ese secret, el workflow falla antes de publicar. Los paquetes ya existentes no rompen el job (`--skip-duplicate`).

Publicación local o al registry Gitea del equipo: `src/DS.Foundation/push.sh` (variables `NUGET_ORG_API_KEY` y `GITEA_NUGET_API_KEY`).

- Las reglas para agentes de IA y para desarrolladores están en [AGENTS.md](AGENTS.md) y en la carpeta [agents/](agents/).
- El plan de mejoras está en [docs/roadmap.md](docs/roadmap.md).
