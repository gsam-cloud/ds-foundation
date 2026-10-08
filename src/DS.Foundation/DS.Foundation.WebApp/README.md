# DS.Foundation.WebApp

Menú principal para aplicaciones ASP.NET Core MVC/Razor:

- Combina los ítems de uno o más orígenes de datos.
- Los filtra según los roles del usuario.
- Arma el árbol de menú.
- Lo dibuja con el tag helper `<ds-main-menu>`, con marcado de Bootstrap 5.

- Target framework: `net8.0` (Razor class library).
- Dependencias: `DS.Foundation` 8.2.6 y el framework compartido de ASP.NET Core.

## Instalación

```xml
<PackageReference Include="DS.Foundation.WebApp" Version="8.3.2" />
```

## Registro

```csharp
using DS.Foundation.WebApp.MainMenu;

builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor(); // MainMenuProvider lo necesita y AddWebAppMainMenu no lo registra
builder.Services
    .AddWebAppMainMenu()                     // IMainMenuProvider (scoped)
    .AddMenuDataSource<MenuPrincipal>();     // IMenuDataSource (scoped); puede agregar varios
```

En `Views/_ViewImports.cshtml`:

```cshtml
@addTagHelper *, DS.Foundation.WebApp
```

## Configuración

No tiene opciones. Cada ítem (`Menu`) se define en código:

| Propiedad | Tipo | Valor por defecto | Uso |
|---|---|---|---|
| `ID` | `string` | `""` | Identificador único; si dos orígenes repiten un `ID`, gana el primero |
| `ParentID` | `string` | `null` | `null` = ítem raíz |
| `Content` | `string` | `""` | Texto visible |
| `Url` | `string` | `""` | Destino; vacío = `#` |
| `Order` | `long` | `0` | Orden entre hermanos |
| `AllowedRoles` | `List<string>` | vacía | Vacía = visible para todos; si no, el usuario necesita alguno de esos roles (sin distinguir mayúsculas) |
| `SelectedClass`, `OnClick` | `string` | `""` | Se copian al modelo pero la vista incluida no los dibuja |

## Uso

```csharp
using DS.Foundation.WebApp.MainMenu.Models;
using DS.Foundation.WebApp.MainMenu.Services;

public class MenuPrincipal : MenuDataSourceBase
{
    protected override IList<Menu> BuildMenuItems(string route) => new List<Menu>
    {
        new Menu { ID = "ventas", Content = "Ventas", Order = 1 },
        new Menu { ID = "pedidos", ParentID = "ventas", Content = "Pedidos", Url = "/pedidos", Order = 1,
                   SelectedClass = SelectedClass(route, "/pedidos") },
        new Menu { ID = "admin", Content = "Administración", Url = "/admin", Order = 2,
                   AllowedRoles = new List<string> { "admin" } },
    };
}
```

En el layout, dentro de un `<ul class="navbar-nav">`:

```cshtml
<ds-main-menu></ds-main-menu>
```

Los roles se leen de los claims `ClaimTypes.Role` del usuario. Para un origen asincrónico (base de datos, API), implemente `IMenuDataSource` directamente.

## Errores frecuentes

| Síntoma | Causa | Solución |
|---|---|---|
| `InvalidOperationException: No IMenuDataSource registered…` | No se agregó ningún origen | Llamar a `.AddMenuDataSource<T>()` |
| `InvalidOperationException: Unable to resolve service for type 'IHttpContextAccessor'` | Falta `AddHttpContextAccessor()` | Registrarlo |
| La etiqueta `<ds-main-menu>` aparece tal cual en el HTML | Falta `@addTagHelper *, DS.Foundation.WebApp` | Agregarlo en `_ViewImports.cshtml` |
| Los submenús no se despliegan | La vista usa clases y atributos de Bootstrap 5 (`dropdown`, `data-bs-toggle`) | Incluir Bootstrap 5 y su JavaScript |
| Un usuario con un solo claim `"admin\|ventas"` no ve ítems | Los roles se comparan claim por claim; no se separan por `\|` | Emitir un claim de rol por cada rol |

## Qué no hacer

- No usar el menú como control de acceso: oculta ítems, pero las rutas deben protegerse con `[Authorize]`.
- No depender de `SelectedClass` ni de `OnClick` en la vista incluida: hoy no se dibujan.

## Cambios

Ver [CHANGELOG.md](CHANGELOG.md).
