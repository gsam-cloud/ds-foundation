# Changelog - DS.Foundation.NHibernate

Versionado: la rama de git fija la versión mayor y menor (la rama `v8.5.0` publica `8.5.x`). Cada cambio, sea una corrección o funcionalidad nueva compatible, sube el último número. Los cambios incompatibles se publican en una rama nueva.

## 8.5.0 - 2026-12-12

### Cambiado

- La versión sube a 8.5.0 (línea `v8.5.0`). Sin cambios de código ni de API pública respecto de 8.4.4.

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
