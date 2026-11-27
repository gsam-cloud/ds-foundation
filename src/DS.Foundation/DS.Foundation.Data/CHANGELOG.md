# Changelog - DS.Foundation.Data

## 9.0.3 - 2026-11-27

### Cambiado

- La dependencia pasa a `DS.Foundation` 9.0.3.

### Cambiado (embalaje)

- Metadatos NuGet: licencia SPDX `MIT` y archivo `LICENSE` incluido en el `.nupkg` (validado al empaquetar).

### Documentación

- README: versión de instalación actualizada a 9.0.3.

## 9.0.2 - 2026-11-27

### Cambiado

- La dependencia pasa a `DS.Foundation` 9.0.2.

### Cambiado (embalaje)

- Metadatos NuGet compartidos en `Directory.Build.props`: `Authors` DS, licencia SPDX `UNLICENSED`.

### Documentación

- README: versión de instalación actualizada a 9.0.2.

## 9.0.1 - 2026-11-16

### Cambiado

- La dependencia pasa a `DS.Foundation` 9.0.1.

### Documentación

- README: `DapperGuidEntity` aclara que el `Id` se genera con `UuidV7.Create()`.
- `PublicAPI.Shipped.txt` registra con `*REMOVED*` MySQL, MariaDB, SQLite, Oracle y `MySqlDbManager`, eliminados en 9.0.0.

## 9.0.0 - 2026-11-15

### Cambiado (incompatible)

- `DbEngine`: solo `PostgreSQL` y `SqlServer`. Eliminados MySQL, MariaDB, SQLite y Oracle.
- `DatabaseAccessPointFactory` usa `PostgreSQL` por defecto.
- Eliminado `MySqlDbManager`.
- `DapperGuidEntity` asigna `UuidV7.Create()` en el constructor.

## 8.4.4 - 2026-11-15

### Cambiado

- La dependencia pasa a `DS.Foundation` 8.4.4. Sin cambios de código ni de API pública.
- La versión sube a 8.4.4 para alinearse con el resto de los paquetes `DS.Foundation.*`.

## 8.4.3 - 2026-11-15

### Documentación

- Se consolida en `PublicAPI.Shipped.txt` `DatabaseAccessPointFactory.TrustServerCertificate` (agregado en 8.4.1). Sin cambios de código.

## 8.4.1 - 2026-10-19

### Cambiado

- La dependencia pasa a `DS.Foundation` 8.4.1.

### Agregado

- `DatabaseAccessPointFactory.TrustServerCertificate`: permite desactivar `TrustServerCertificate` en las cadenas de SQL Server. Por defecto sigue en `true`.

### Corregido

- `DatabaseAccessPointFactory` entrecomilla los valores con `;`, `=` o comillas: una contraseña con esos caracteres ya no rompe la cadena de conexión. Las cadenas de SQL Server y SQLite ya no terminan en `;`.
- Los `*DbManager` interpretan la cadena con `DbConnectionStringBuilder`: aceptan valores entrecomillados y claves en cualquier combinación de mayúsculas y minúsculas.
- `PostgresDbManager.Reset()` y `SqlServerDbManager.Reset()` se conectan a `postgres` o `master` en lugar de a la base que eliminan, entrecomillan el nombre y liberan los comandos. En PostgreSQL, un nombre con mayúsculas ahora se crea tal cual, igual que el de la cadena de conexión.
- `NHibernateEntity<T>.GetHashCode()` vuelve a guardar el primer valor calculado: una entidad agregada a un `HashSet` o `Dictionary` antes de asignarle `Id` ya no se pierde. Un `Id` nulo (por ejemplo, `string`) ya no lanza `NullReferenceException`, ni en `NHibernateEntity<T>` ni en `AgnosticEntity<T>`.

## 8.4.0 - 2026-10-19

### Obsoleto

- `FluentMigratorUpdater.ScanInExecutingAssembly()` queda marcado `[Obsolete]` y se eliminará en la próxima versión mayor. Escanea el ensamblado DS.Foundation.Data y no el de la aplicación, así que nunca encuentra sus migraciones. Reemplazar la llamada por `ScanIn(typeof(UnaMigracion).Assembly)`.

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
