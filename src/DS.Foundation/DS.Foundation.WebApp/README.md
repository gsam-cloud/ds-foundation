# DS.Foundation.WebApp

Menú principal para aplicaciones ASP.NET Core MVC/Razor:

- Combina los ítems de uno o más orígenes de datos.
- Los filtra según los roles del usuario: los roles generales y, si se configura, los roles que tiene en la aplicación actual.
- Arma el árbol de menú.
- Lo dibuja con el tag helper `<ds-main-menu>`, con marcado de Bootstrap 5.

- Target framework: `net8.0` (Razor class library).
- Dependencias: `DS.Foundation.Authentication` 8.4.0 (y por ella `DS.Foundation`) y el framework compartido de ASP.NET Core.

## Instalación

```xml
<PackageReference Include="DS.Foundation.WebApp" Version="8.5.0" />
```

## Registro

```csharp
using DS.Foundation.WebApp.MainMenu;

builder.Services.AddControllersWithViews();
builder.Services
    .AddWebAppMainMenu(options => options.ApplicationCode = "CRM") // IMainMenuProvider (scoped), IHttpContextAccessor y MainMenuOptions
    .AddMenuDataSource<MenuPrincipal>();                           // IMenuDataSource (scoped); puede agregar varios
```

`AddWebAppMainMenu()` sin parámetros sigue disponible y filtra solo por roles generales.

En `Views/_ViewImports.cshtml`:

```cshtml
@addTagHelper *, DS.Foundation.WebApp
```

## Configuración

### `MainMenuOptions`

| Propiedad | Tipo | Valor por defecto | Obligatoria |
|---|---|---|---|
| `ApplicationCode` | `string` | `""` | No. Si tiene valor, los roles del usuario en esa aplicación (claim `ApplicationRoles`) se suman a los roles generales. Se compara sin distinguir mayúsculas |

### Ítems del menú (`Menu`)

Cada ítem se define en código:

| Propiedad | Tipo | Valor por defecto | Uso |
|---|---|---|---|
| `ID` | `string` | `""` | Identificador único; si dos orígenes repiten un `ID`, gana el primero |
| `ParentID` | `string` | `null` | `null` = ítem raíz |
| `Content` | `string` | `""` | Texto visible |
| `Url` | `string` | `""` | Destino; vacío = `#` |
| `Order` | `long` | `0` | Orden entre hermanos |
| `AllowedRoles` | `List<string>` | vacía | Vacía = visible para todos; si no, el usuario necesita alguno de esos roles (sin distinguir mayúsculas) |
| `SelectedClass`, `OnClick` | `string` | `""` | `SelectedClass` se aplica en la vista; `OnClick` no se dibuja aún |

### Roles que se usan para filtrar

1. Roles generales: `UserHelper.Roles`, es decir un rol por claim `ClaimTypes.Role`. También acepta el formato anterior a `DS.Foundation.Authentication` 8.4.0, con varios roles separados por `|` en un solo claim.
2. Roles de aplicación: si `ApplicationCode` tiene valor, los roles de la entrada de `ApplicationRoles` con ese código (`UserHelper.GetApplicationRoles`).

`AllowedRoles` se compara contra la unión de ambos.

## Uso

```csharp
using DS.Foundation.WebApp.MainMenu;
using DS.Foundation.WebApp.MainMenu.Models;
using DS.Foundation.WebApp.MainMenu.Services;

public class MenuPrincipal : MenuDataSourceBase
{
    protected override IList<Menu> BuildMenuItems(MenuRequestContext context) => new List<Menu>
    {
        new Menu { ID = "ventas", Content = "Ventas", Order = 1 },
        new Menu { ID = "pedidos", ParentID = "ventas", Content = "Pedidos", Url = "/pedidos", Order = 1,
                   SelectedClass = SelectedClass(context.Route, "/pedidos"),
                   AllowedRoles = new List<string> { "SELLER" } },       // rol en la aplicación CRM
        new Menu { ID = "admin", Content = "Administración", Url = "/admin", Order = 2,
                   AllowedRoles = new List<string> { "admin" } },        // rol general
    };
}
```

En el layout, dentro de un `<ul class="navbar-nav">`:

```cshtml
<ds-main-menu></ds-main-menu>
```

`IMenuDataSource.GetMenuItemsAsync` recibe un `MenuRequestContext` con la ruta actual, los roles ya combinados (`UserRoles`), la autoridad del request (`RequestAuthority`, usa `X-Forwarded-Host` cuando está presente) y el `CancellationToken`.

Para un origen asincrónico (base de datos, API), implemente `IMenuDataSource` directamente.

### Menú desde un árbol publicado (servicio centralizado)

1. Implemente `IPublishedMenuTreeLoader` (HTTP, caché por request y manejo de errores en su aplicación).
2. Mapee la respuesta del servicio a `PublishedMenuModule` / `PublishedMenuNode`.
3. Registre:

```csharp
builder.Services
    .AddWebAppMainMenu()
    .AddPublishedMenuTreeDataSource(o => o.SystemCode = "OBX");
builder.Services.AddScoped<IPublishedMenuTreeLoader, MiMenuTreeLoader>();
```

`PublishedMenuTreeDataSource` no filtra por `AllowedRoles`; la visibilidad debe venir del publicador del árbol (incluidos nodos deshabilitados: el mapper no recorre descendientes de un nodo `Disabled`, coherente con gst-menu-service). Las URLs relativas vs absolutas se resuelven con `PublishedMenuUrlBuilder` según `BaseUrl`, `Segment` y `RequestAuthority`.

## Errores frecuentes

| Síntoma | Causa | Solución |
|---|---|---|
| `InvalidOperationException: No IMenuDataSource registered…` | No se agregó ningún origen | Llamar a `.AddMenuDataSource<T>()` |
| No aparecen los ítems de un rol de aplicación | Falta `ApplicationCode`, no coincide con el código del token, o el token fue emitido con una versión anterior a 8.4.0 de `DS.Foundation.Authentication` | Configurar `AddWebAppMainMenu(o => o.ApplicationCode = "…")` y emitir el token con 8.4.0 o posterior |
| `JsonException` al dibujar el menú | El claim `ApplicationRoles` no es JSON válido | Emitir el token con `JsonWebTokenService` |
| La etiqueta `<ds-main-menu>` aparece tal cual en el HTML | Falta `@addTagHelper *, DS.Foundation.WebApp` | Agregarlo en `_ViewImports.cshtml` |
| Los submenús no se despliegan | La vista usa clases y atributos de Bootstrap 5 (`dropdown`, `data-bs-toggle`) | Incluir Bootstrap 5 y su JavaScript |

## Qué no hacer

- No usar el menú como control de acceso: oculta ítems, pero las rutas deben protegerse con `[Authorize]`.
- No depender de `OnClick` en la vista incluida: hoy no se dibuja.

## Cambios

Ver [CHANGELOG.md](CHANGELOG.md).
