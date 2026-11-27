# Changelog - DS.Foundation.NHibernate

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

- Dependencias `DS.Foundation` y `DS.Foundation.Data` 9.0.0. Sin cambios de API pública.

## 8.4.4 - 2026-11-15

### Cambiado

- Las dependencias pasan a `DS.Foundation` 8.4.4 y `DS.Foundation.Data` 8.4.4. Sin cambios de código ni de API pública en este paquete.
- La versión sube a 8.4.4 para alinearse con el resto de los paquetes `DS.Foundation.*`.

## 8.4.0 - 2026-10-19

### Cambiado

- Las dependencias pasan a `DS.Foundation` 8.4.0 y `DS.Foundation.Data` 8.4.0. Revisar sus changelogs: `DsCryptographyService` exige que la aplicación cargue `CryptographyOptions` (falla si faltan la clave o el IV), la semana de `DateTimeRange` empieza el lunes y `FluentMigratorUpdater.ScanInExecutingAssembly` queda obsoleto.
- La versión sube a 8.4.0 para alinearse con el resto de los paquetes `DS.Foundation.*`. Sin cambios de código ni de API pública.

### Documentación

- El paquete incluye la documentación XML (`lib/netstandard2.0/DS.Foundation.NHibernate.xml`), este `CHANGELOG.md`, `PublicAPI.Shipped.txt` con la API pública y un `README.md` (primera versión).
- Los metadatos del paquete ya no incluyen la URL ni el commit del repositorio de origen.
- La versión 8.3.2 no se publicó: su contenido está incluido en esta versión.

## 8.3.1 - 2026-09-08

- Mantenimiento: actualización de dependencias de la familia 8.3.

## 8.3.0 - 2026-06-27

- El paquete vuelve a publicarse: `AddNHibernate`, `SessionWrapper`, `SessionFactoryWrapper` y `NHibernateBusinessLogicManager`.

## Historial anterior

Reconstruido desde el historial de git.

- 8.0.0 - 8.1.0 (2024): migración a .NET 8 y actualización de NHibernate.
- 6.0.14 - 6.0.30 (2023): primeras versiones y extensiones de registro.
