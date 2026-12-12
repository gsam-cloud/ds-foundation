# Changelog - DS.Foundation.WebApp

Versionado: la rama de git fija la versión mayor y menor (la rama `v8.5.0` publica `8.5.x`). Cada cambio, sea una corrección o funcionalidad nueva compatible, sube el último número. Los cambios incompatibles se publican en una rama nueva.

## 8.5.0 - 2026-12-11

### Comportamiento

- `PublishedMenuTreeMapper`: un nodo `Disabled` se omite y no se recorren sus hijos (alineado con gst-menu-service; defensa ante payloads legacy).

### Agregado

- `MenuRequestContext` (ruta, roles, autoridad del request, cancelación).
- Menú desde árbol publicado: `PublishedMenuModule`, `PublishedMenuNode`, `PublishedMenuTreeMapper`, `PublishedMenuUrlBuilder`, `IPublishedMenuTreeLoader`, `PublishedMenuTreeOptions`, `PublishedMenuTreeDataSource` y `MainMenuBuilder.AddPublishedMenuTreeDataSource`.

### Cambiado

- **Incompatible:** `IMenuDataSource.GetMenuItemsAsync` recibe `MenuRequestContext` en lugar de `(route, userRoles, cancellationToken)`.
- **Incompatible:** `MenuDataSourceBase.BuildMenuItems` recibe `MenuRequestContext`.
- La vista del menú aplica `SelectedClass` y distingue ítems hoja en la barra raíz vs submenú.

## 8.4.4 - 2026-11-15

### Cambiado

- La dependencia pasa a `DS.Foundation.Authentication` 8.4.4 (incluye `DS.Foundation` 8.4.4). Sin cambios de código ni de API pública en este paquete.
- La versión sube a 8.4.4 para alinearse con el resto de los paquetes `DS.Foundation.*`.

## 8.4.0 - 2026-10-19

### Agregado

- `MainMenuOptions.ApplicationCode` y la sobrecarga `AddWebAppMainMenu(Action<MainMenuOptions>)`. Si `ApplicationCode` tiene valor, los roles del usuario en esa aplicación (claim `ApplicationRoles` de `DS.Foundation.Authentication` 8.4.0) se suman a los roles generales al filtrar el menú.
- Constructor de `MainMenuProvider` que recibe `IOptions<MainMenuOptions>`. El constructor anterior se mantiene y usa opciones vacías.

### Corregido

- Los roles generales se leen con `UserHelper.Roles`: acepta un claim por rol (formato de `DS.Foundation.Authentication` 8.4.0) y también los roles separados por `|` en un solo claim (formato anterior), que antes no coincidían con `AllowedRoles`.
- `AddWebAppMainMenu` registra `IHttpContextAccessor`; ya no hace falta llamar a `AddHttpContextAccessor()`.

### Cambiado

- La dependencia pasa de `DS.Foundation` 8.2.6 a `DS.Foundation.Authentication` 8.4.0, que trae `DS.Foundation` 8.4.0.

### Documentación

- El paquete incluye la documentación XML (`lib/net8.0/DS.Foundation.WebApp.xml`), este `CHANGELOG.md`, `PublicAPI.Shipped.txt` con la API pública y un `README.md` (primera versión).
- Los metadatos del paquete ya no incluyen la URL ni el commit del repositorio de origen.
- La versión 8.3.2 no se publicó: su contenido está incluido en esta versión.

## 8.3.1 - 2026-09-08

- Mantenimiento: actualización de dependencias de la familia 8.3.

## 8.3.0 - 2026-06-20

- Primera versión publicada: menú principal para aplicaciones ASP.NET Core MVC (`AddWebAppMainMenu`, `IMenuDataSource`, `<ds-main-menu>`).
