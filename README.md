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

En **GitHub** (`gsam-cloud/ds-foundation`), cada push a `v8.5.0` dispara [.github/workflows/publish-nuget.yml](.github/workflows/publish-nuget.yml): build Release de los proyectos SDK (los de .NET Framework no se publican y no compilan en el runner Linux), tests unitarios, login OIDC con nuget.org y push de los nueve paquetes activos.

**Publicación de confianza** ([documentación](https://learn.microsoft.com/nuget/nuget-org/trusted-publishing)): nuget.org ya no exige API keys de larga duración para este flujo. Configurá una directiva en nuget.org (usuario → **Publicación de confianza**):

| Campo en nuget.org | Valor |
|---|---|
| Propietario del repositorio | `gsam-cloud` |
| Repositorio | `ds-foundation` |
| Archivo de flujo de trabajo | `publish-nuget.yml` (solo el nombre del archivo) |
| Entorno | vacío (salvo que el workflow use `environment:`) |

El propietario de la directiva debe ser quien posee los paquetes `DS.Foundation.*` (usuario u organización). Definí ámbitos según qué paquetes puede publicar el workflow.

**Secret en GitHub** (Settings → Secrets and variables → Actions):

| Nombre | Valor |
|---|---|
| `NUGET_USER` | Nombre de usuario/perfil en nuget.org (no el correo) |

El job pide `permissions: id-token: write` para que Acciones de GitHub emita el token OIDC que nuget.org valida. La API key que devuelve `NuGet/login` es **temporal** (~1 h): el workflow la solicita justo antes del push.

Si el repositorio en GitHub es privado, la directiva puede quedar en ventana de activación de 7 días hasta la primera publicación exitosa ([detalle](https://learn.microsoft.com/nuget/nuget-org/trusted-publishing)).

Los paquetes ya existentes no rompen el job (`--skip-duplicate`).

Publicación local o al registry Gitea: `src/DS.Foundation/push.sh` (sigue usando `NUGET_ORG_API_KEY` y `GITEA_NUGET_API_KEY` si tenés key clásica o otro mecanismo).

- Las reglas para agentes de IA y para desarrolladores están en [AGENTS.md](AGENTS.md) y en la carpeta [agents/](agents/).
- El plan de mejoras está en [docs/roadmap.md](docs/roadmap.md).
