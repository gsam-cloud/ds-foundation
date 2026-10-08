# Changelog - DS.Foundation.Data

Versionado según [SemVer](https://semver.org/lang/es/): mayor = cambios incompatibles, menor = funcionalidad nueva compatible, parche = correcciones y documentación.

## 9.0.0 - 2026-10-08

### Eliminado (incompatible)

- `FluentMigratorUpdater.ScanInExecutingAssembly()`. Escaneaba el ensamblado DS.Foundation.Data y no el de la aplicación, así que nunca encontraba sus migraciones. Migración: reemplazar la llamada por `ScanIn(typeof(UnaMigracion).Assembly)`.
- Se eliminó sin pasar antes por `[Obsolete]`, por decisión explícita.

### Documentación

- El paquete incluye la documentación XML (`lib/netstandard2.0/DS.Foundation.Data.xml`), este `CHANGELOG.md`, `PublicAPI.Shipped.txt` con la API pública y un `README.md` reorganizado.
- Los metadatos del paquete ya no incluyen la URL ni el commit del repositorio de origen.
- La versión 8.3.7 no se publicó: su contenido está incluido en esta versión.

## 8.3.6 - 2026-09-16

### Corregido

- `FluentMigratorUpdater.Run(tag)` aplica solo las migraciones con la etiqueta indicada.

## 8.3.5 - 2026-09-16

### Agregado

- `FluentMigratorUpdater.Run(tag)`: parámetro opcional para aplicar solo las migraciones etiquetadas.

## 8.3.4 - 2026-06-07

### Cambiado

- La cadena de conexión de SQL Server generada por `DatabaseAccessPointFactory` incluye `TrustServerCertificate=True`.

## 8.3.3 - 2026-06-02

### Corregido

- Cadenas de conexión correctas por motor en `DatabaseAccessPointFactory` (MySQL, MariaDB, SQL Server, PostgreSQL, Oracle, SQLite).

## 8.3.2 - 2026-06-02

- `DatabaseAccessPointFactory` admite crear varios puntos de acceso.

## 8.3.1 - 2026-05-31

- Mantenimiento: alineación de versiones con la familia 8.3.

## Historial anterior

Reconstruido desde el historial de git. Las versiones que solo actualizaban el número de versión o dependencias se agrupan como mantenimiento.

- 8.2.5 (2026-03-07): `FluentMigratorUpdater.SetVersionTableMetaDataType` permite reemplazar la tabla de versiones.
- 8.2.1 (2025-08-06): el paquete pasa a `netstandard2.0`.
- 8.1.6 (2025-04-03): `DatabaseAccessPointFactory`.
- 8.1.4 (2024-12-12): corrección del índice único de la tabla de versiones de FluentMigrator.
- 8.1.3 (2024-10-11): FluentMigrator 6.2.0 y actualización de dependencias con vulnerabilidades.
- 8.1.1 (2024-07-17): `MySqlDbManager`, `PostgresDbManager`, `SqlServerDbManager`.
- 8.0.8 (2024-05-06): FluentMigrator usa la tabla `__fm_migration_history`.
- 8.0.6 (2024-04-12): `AuditableEntity<T>`.
- 8.0.3 (2024-02-08): `DS.Foundation.Data.FluentMigrator` se unifica en este paquete.
- 8.0.1 - 8.0.9, 8.2.2 - 8.2.4, 8.1.25 - 8.1.26: mantenimiento.
- 6.0.22 - 6.0.30 (2023): primeras versiones.
