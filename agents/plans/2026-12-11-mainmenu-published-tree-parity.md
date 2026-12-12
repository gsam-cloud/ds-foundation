---
title: MainMenu WebApp — paridad con gst-onebox-logistica
status: done
created: 2026-12-11
updated: 2026-12-11
summary: Extender DS.Foundation.WebApp para menú desde árbol publicado (gst-menu-service) con DTOs neutros, MenuRequestContext, loader en la app y vista con SelectedClass; breaking en rama nueva; logística mantiene fork hasta validación.
---

## Context

gst-onebox-logistica duplica `Foundation/Menu` en lugar de usar el paquete `DS.Foundation.WebApp`. Funcionalmente el fork añade:

- Menú desde **gst-menu-service** (árbol filtrado por JWT en el servicio).
- **Aplanado** de descendientes bajo el `system` configurado (`System:Code`).
- **URLs** relativas vs absolutas según autoridad del ítem vs request (`MenuUrlBuilder`, `X-Forwarded-Host`).
- Nodos **Disabled**, **SortOrder**, **SelectedClass** por ruta.
- Memoización y política de fallo en la **app** (`MenuTreeAccessor`), no en el motor del menú.

Objetivo: que **DS.Foundation.WebApp** soporte ese comportamiento sin acoplar el HTTP del servicio ni `IConfiguration` dentro del paquete (reglas de library + WebApp como integración ASP.NET).

## Decisiones (acordadas)

| Tema | Elección |
|---|---|
| Ubicación | Extender **DS.Foundation.WebApp** |
| Contratos | **DTOs neutros** (`PublishedMenuModule` / `PublishedMenuNode` o nombres finales equivalentes) |
| Contexto en data source | **Breaking**: `IMenuDataSource` recibe `MenuRequestContext` |
| Publicación breaking | **Rama nueva** (ej. `v8.5.0`); sin shim en 8.4.x |
| Carga del árbol | **`IPublishedMenuTreeLoader`** implementado en cada app; Foundation solo aplanado |
| Logística | **Mantener fork** hasta validar; migración posterior |

## Pasos propuestos

### ds-foundation (rama `v8.5.0` / paquete WebApp)

- [x] **`MenuRequestContext`**: `Route` (`PathString` o `string`), `UserRoles`, `RequestAuthority` (host:puerto ya normalizado; lectura de `X-Forwarded-Host` documentada como responsabilidad del provider al armar el contexto).
- [x] Cambiar **`IMenuDataSource.GetMenuItemsAsync(MenuRequestContext)`** y actualizar **`MainMenuProvider`** para construir el contexto desde `IHttpContextAccessor` (misma lógica de roles que hoy: `UserHelper` + `ApplicationCode`).
- [x] Actualizar **`MenuDataSourceBase`**: `BuildMenuItems(MenuRequestContext)` o pasar solo `route` como hoy + contexto para extensión futura; mantener `FilterByRoles`, `SelectedClass`, `GenerateId`.
- [x] **DTOs neutros** para árbol publicado (campos mínimos: `Code`, `Name`, `Disabled`, `Items`/`Children`, `SortOrder`, `BaseUrl`, `Segment`, etc.).
- [x] **`PublishedMenuTreeMapper`** (nombre final TBD): port de `MenuTreeMapping.FlattenAll` — sistema por código, omitir disabled, IDs compuestos, `SelectedClass`, delegar URL a **`PublishedMenuUrlBuilder`** (port de `MenuUrlBuilder`).
- [x] **`PublishedMenuTreeDataSource`** : `IMenuDataSource` que inyecta `IPublishedMenuTreeLoader` + opciones (`PublishedMenuTreeOptions`: `SystemCode`, …) vía `IOptions`; **no** filtra por `AllowedRoles` si la lista viene vacía (documentado: visibilidad en el servicio).
- [x] **`IPublishedMenuTreeLoader`**: `Task<IReadOnlyList<PublishedMenuModule>> LoadAsync(CancellationToken)`; sin HTTP en Foundation.
- [x] **Vista `_MainMenuPartial.cshtml`**: pintar **`SelectedClass`**; corregir hojas en raíz (`nav-item` / `nav-link` vs `dropdown-item`) para paridad de comportamiento de navegación con logística. **`OnClick`** sigue fuera de alcance salvo que se pida explícitamente.
- [x] Tests: mapper (URLs same/cross authority, disabled, orden), provider (contexto pasado al data source), data source publicado con loader fake.
- [x] **README** + **CHANGELOG** + **PublicAPI.Shipped.txt** en WebApp.

### gst-onebox-logistica (fase posterior, fork temporal)

- [ ] Referenciar WebApp **8.5.x** cuando exista rama publicada.
- [ ] Implementar **`IPublishedMenuTreeLoader`** sobre `MenuServiceClient` / `MenuTreeAccessor`.
- [ ] Mapear `MenuModuleContract` (local) → DTOs neutros de Foundation (o deserializar directo si forma coincide).
- [ ] Registrar `AddWebAppMainMenu(o => o.ApplicationCode = …).AddMenuDataSource<PublishedMenuTreeDataSource>()` y eliminar `Foundation/Menu/*`.
- [ ] Validar en ambiente real; luego retirar fork.

## Riesgos e impacto

- **Breaking** en `IMenuDataSource`: cualquier app que use WebApp MainMenu debe actualizar en el salto a 8.5.x (hoy pocos consumidores; logística aún no usa el paquete para MainMenu).
- **Duplicación temporal**: fork en logística + nuevo código en Foundation hasta migración.
- **Contratos neutros**: puede requerir mapeo JSON en cada app; evita dependencia NuGet de gst-menu-service en Foundation.
- **Tenant / config**: `SystemCode` y URLs del servicio siguen en Options del host; Foundation no lee `IConfiguration` directamente.

## Validación

- `dotnet test` en `DS.Foundation.Test` (casos WebApp MainMenu nuevos + existentes actualizados).
- `dotnet build` WebApp a `artifacts/build-verify/webapp`.
- Manual (post-migración logística): menú con items cross-app, item activo, menú vacío si falla gst-menu-service, entorno/header como hoy.