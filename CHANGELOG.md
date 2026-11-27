# Changelog

Cada paquete tiene su propia versión y su propio `CHANGELOG.md`, que además se incluye dentro del `.nupkg`.

| Paquete | Changelog |
|---|---|
| DS.Foundation | [src/DS.Foundation/DS.Foundation/CHANGELOG.md](src/DS.Foundation/DS.Foundation/CHANGELOG.md) |
| DS.Foundation.Authentication | [src/DS.Foundation/DS.Foundation.Authentication/CHANGELOG.md](src/DS.Foundation/DS.Foundation.Authentication/CHANGELOG.md) |
| DS.Foundation.Authentication.AspNetCore | [src/DS.Foundation/DS.Foundation.Authentication.AspNetCore/CHANGELOG.md](src/DS.Foundation/DS.Foundation.Authentication.AspNetCore/CHANGELOG.md) |
| DS.Foundation.Automation | [src/DS.Foundation/DS.Foundation.Automation/CHANGELOG.md](src/DS.Foundation/DS.Foundation.Automation/CHANGELOG.md) |
| DS.Foundation.Data | [src/DS.Foundation/DS.Foundation.Data/CHANGELOG.md](src/DS.Foundation/DS.Foundation.Data/CHANGELOG.md) |
| DS.Foundation.Licensing | [src/DS.Foundation/DS.Foundation.Licensing/CHANGELOG.md](src/DS.Foundation/DS.Foundation.Licensing/CHANGELOG.md) |
| DS.Foundation.MultiTenancy | [src/DS.Foundation/DS.Foundation.MultiTenancy/CHANGELOG.md](src/DS.Foundation/DS.Foundation.MultiTenancy/CHANGELOG.md) |
| DS.Foundation.MultiTenancy.AspNetCore | [src/DS.Foundation/DS.Foundation.MultiTenancy.AspNetCore/CHANGELOG.md](src/DS.Foundation/DS.Foundation.MultiTenancy.AspNetCore/CHANGELOG.md) |
| DS.Foundation.NHibernate | [src/DS.Foundation/DS.Foundation.NHibernate/CHANGELOG.md](src/DS.Foundation/DS.Foundation.NHibernate/CHANGELOG.md) |
| DS.Foundation.WebApi | [src/DS.Foundation/DS.Foundation.WebApi/CHANGELOG.md](src/DS.Foundation/DS.Foundation.WebApi/CHANGELOG.md) |
| DS.Foundation.WebApp | [src/DS.Foundation/DS.Foundation.WebApp/CHANGELOG.md](src/DS.Foundation/DS.Foundation.WebApp/CHANGELOG.md) |

## Nota sobre la versión 8.4.0

Antes este archivo documentaba los cambios de seguridad de JWT como "8.4.0", pero esos cambios salieron como `DS.Foundation.Authentication` 8.3.1 (validación criptográfica del JWT) y 8.3.2 (configuración en `System:Authentication:Jwt`), junto con `DS.Foundation.Authentication.AspNetCore` 8.3.1 y 8.3.2.

La versión 8.4.0 publicada el 2026-10-19 es otra: todos los paquetes salen con esa versión, con la documentación empaquetada, los roles por aplicación y las correcciones descriptas en el changelog de cada paquete.

La versión 9.0.0 (2026-11-15) es la Etapa A de multitenancy: solo SQL Server y PostgreSQL, `UserId` como `Guid`, `UuidV7` y los paquetes `DS.Foundation.MultiTenancy*`. Ver el changelog de cada paquete para la guía de migración.

La versión 9.0.1 (2026-11-16) corrige el generador `UuidV7` y completa la documentación de la Etapa A.

La versión 9.0.3 (2026-11-27) pasa la licencia SPDX a `MIT`, incluye el archivo `LICENSE` en cada `.nupkg`, actualiza `build.sh` / `clean.sh` y agrega `deploy.sh` para copiar paquetes a una carpeta local antes de publicar.

La versión 9.0.2 (2026-11-27) agrega metadatos NuGet (`Authors` DS, licencia SPDX `UNLICENSED`), alinea los README de instalación con la versión publicada y documenta el checklist de release en `agents/rules/packages.md`.
