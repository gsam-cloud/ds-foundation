### ds-foundation

Biblioteca fundacional de aplicaciones web y microservicios desarrollados con .NET.

## Paquetes NuGet

| Paquete | TFM | Versión actual |
|---------|-----|----------------|
| DS.Foundation | netstandard2.0 | 8.2.9 |
| DS.Foundation.Data | netstandard2.0 | 8.2.5 |
| DS.Foundation.WebApi | netstandard2.0 | 8.2.5 |
| DS.Foundation.Authentication | netstandard2.0 | **8.3.0** |
| DS.Foundation.Authentication.AspNetCore | net8.0 | **8.3.0** |
| DS.Foundation.Licensing | netstandard2.0 | 8.2.0 |
| DS.Foundation.Automation | netstandard2.0 | 8.2.0 |

Cada paquete incluye `README.md` en NuGet.org al publicar.

## Autenticación (8.3+)

```xml
<PackageReference Include="DS.Foundation.Authentication" Version="8.3.0" />
<PackageReference Include="DS.Foundation.Authentication.AspNetCore" Version="8.3.0" />
```

Ver [CHANGELOG.md](CHANGELOG.md).

## Familias de releases

### v8.0.0

Compila con .NET 8. Incluía `WebApiClient` con RestSharp y dependencias antiguas.

### v8.1.0

Compila con .NET 8. DLLs actualizadas y DbManagers.

### v8.2.0

Compatible con **.NET Standard 2.0** en el núcleo y paquetes de datos/WebApi.

### v8.3.0

Authentication dividido en núcleo (netstandard2.0) + AspNetCore (net8.0).

## Solución

`src/DS.Foundation/DS.Foundation.sln` — incluye proyectos legacy .NET Framework 4.7.2 / 4.6.2 para compatibilidad.

## Build

```bash
dotnet build src/DS.Foundation/DS.Foundation.sln -c Release
dotnet test src/DS.Foundation/DS.Foundation.sln -c Release
```
