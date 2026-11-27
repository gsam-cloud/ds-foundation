# Changelog - DS.Foundation.WebApp

## 9.0.3 - 2026-11-27

### Cambiado (embalaje)

- Metadatos NuGet: licencia SPDX `MIT` y archivo `LICENSE` incluido en el `.nupkg` (validado al empaquetar).

### Documentación

- README: versión de instalación actualizada a 9.0.3.

## 9.0.2 - 2026-11-27

### Cambiado (embalaje)

- Metadatos NuGet compartidos en `Directory.Build.props`: `Authors` DS, licencia SPDX `UNLICENSED`.

### Documentación

- README: versión de instalación actualizada a 9.0.2.

## 9.0.1 - 2026-11-16

### Cambiado

- La versión sube a 9.0.1 para alinearse con el resto de los paquetes `DS.Foundation.*`. Sin cambios de código ni de API pública.

## 9.0.0 - 2026-11-15

### Cambiado

- Versión alineada a la familia 9.0.0; dependencia `DS.Foundation.Authentication` 9.0.0. Sin cambios de API pública.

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
