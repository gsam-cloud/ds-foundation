# DS.Foundation.Data

Acceso a datos común para aplicaciones DS:

- `DatabaseAccessPointOptions`, que describe una conexión (motor, cadena de conexión y esquema).
- `DatabaseAccessPointFactory`, que arma esa conexión desde un `DataStoreOptions`.
- `FluentMigratorUpdater`, que ejecuta migraciones de FluentMigrator.
- Administradores de bases de datos para SQL Server, PostgreSQL y MySQL.
- Clases base de entidades para Dapper y NHibernate.

- Target framework: `netstandard2.0`.
- Dependencias: `DS.Foundation`, FluentMigrator 6.2 (runners de SQL Server, PostgreSQL y MySQL), `Npgsql`, `MySqlConnector`.

## Instalación

```xml
<PackageReference Include="DS.Foundation.Data" Version="8.5.0" />
```

## Registro

El paquete no registra servicios en DI. Las clases se crean directamente con un `DatabaseAccessPointOptions`. Para registrar NHibernate use el paquete `DS.Foundation.NHibernate`.

## Configuración

### `DatabaseAccessPointOptions`

| Propiedad | Tipo | Valor por defecto | Obligatoria |
|---|---|---|---|
| `Engine` | `DbEngine` (`SqlServer`, `PostgreSQL`, `MySQL`, `SQLite`, `MariaDB`, `Oracle`) | `0` (sin motor) | Sí |
| `ConnectionString` | `string` | `""` | Sí |
| `Schema` | `string` | `""` | No. Si tiene valor, FluentMigrator aplica las migraciones en ese esquema |
| `Version` | `string` | `""` | No |

### Cadenas generadas por `DatabaseAccessPointFactory.CreateFrom(DataStoreOptions)`

Solo para `DataStoreOptions.Type == Database`; con otro tipo devuelve `null`. Usa `Host`, `Port`, `Path` (nombre de la base), `Security.Username` y `Security.Password`.

| Motor | Formato | Esquema |
|---|---|---|
| MySQL, MariaDB | `Server=…;Port=…;Database=…;User ID=…;Password=…` | `""` |
| SQL Server | `Server=host,port;Database=…;User ID=…;Password=…;TrustServerCertificate=True` | `dbo` |
| PostgreSQL | `Host=…;Port=…;Database=…;Username=…;Password=…` | `public` |
| Oracle | `Data Source=host:port/path;User ID=…;Password=…` | `""` |
| SQLite | `Data Source=path` | `""` |

El motor por defecto de la fábrica es `MySQL` (`new DatabaseAccessPointFactory()`).

Los valores con `;`, `=` o comillas (por ejemplo, una contraseña) se entrecomillan según el formato de cadenas de conexión de ADO.NET, así que no rompen la cadena.

En SQL Server, `TrustServerCertificate=True` acepta el certificado del servidor sin validarlo. Es el valor por defecto por compatibilidad; en producción, con un certificado de confianza, desactivarlo:

```csharp
var factory = new DatabaseAccessPointFactory(DbEngine.SqlServer) { TrustServerCertificate = false };
```

## Uso

### Ejecutar migraciones

```csharp
using DS.Foundation.Configuration;
using DS.Foundation.Configuration.Options;
using DS.Foundation.Data.FluentMigrator;

var dap = new DatabaseAccessPointOptions
{
    Engine = DbEngine.PostgreSQL,
    ConnectionString = connectionString,
    Schema = "public",
};

new FluentMigratorUpdater(dap)
    .ScanIn(typeof(MiPrimeraMigracion).Assembly)
    .Run();              // todas las migraciones pendientes

new FluentMigratorUpdater(dap)
    .ScanIn(typeof(MiPrimeraMigracion).Assembly)
    .Run("datos-demo");  // solo las migraciones con [Tags("datos-demo")]
```

- Motores soportados por `FluentMigratorUpdater`: SQL Server, PostgreSQL, MySQL y MariaDB (con el runner de MySQL 8).
- La tabla de versiones es `__fm_migration_history` (`CustomVersionTableMetaData`). Para usar otra, herede de `CustomVersionTableMetaData` y pásela con `SetVersionTableMetaDataType(typeof(MiTabla))`.
- `ScanInAllAssemblies()` busca en los ensamblados cargados las clases que implementan `IFluentMigratorRepository`.
- `Run` es sincrónico y escribe el log de FluentMigrator en la consola.

### Crear la conexión desde `DataStoreOptions`

```csharp
var dap = new DatabaseAccessPointFactory(DbEngine.SqlServer).CreateFrom(dataStoreOptions);
```

### Administrar bases (pruebas y herramientas)

```csharp
var manager = new PostgresDbManager(dap);
List<string> tablas = manager.ListTables();   // esquema public
manager.Execute("UPDATE ...");                // sentencia sin parámetros
manager.Reset();                               // DROP DATABASE + CREATE DATABASE de la base de la cadena
```

`Reset()` en PostgreSQL y SQL Server se conecta a la base de mantenimiento (`postgres` o `master`), así que el usuario necesita acceso a ella y permiso para crear bases. Falla si otras sesiones están usando la base.

### Entidades

- `AgnosticEntity<T>`: identidad por `Id`; `==` y `Equals` comparan `Id`.
- `AuditableEntity<T>`: agrega `Deleted`, `AudWhen` (ticks UTC), `AudWho` y `AudWhat`.
- `DapperGuidEntity`: `Id` `Guid` generado al construir. `DapperAuditableEntity` agrega `IsDeleted` y `UpdateDateTime` (hora local).
- `NHibernateEntity<T>`: igualdad compatible con entidades transitorias de NHibernate.

## Errores frecuentes

| Síntoma | Causa | Solución |
|---|---|---|
| `Exception: database engine not supported` | `FluentMigratorUpdater` con SQLite, Oracle o sin `Engine` | Usar SQL Server, PostgreSQL, MySQL o MariaDB |
| No se aplica ninguna migración con `ScanInExecutingAssembly()` (advertencia CS0618) | Está obsoleto: escanea DS.Foundation.Data y no su ensamblado | Usar `ScanIn(typeof(UnaMigracion).Assembly)` |
| No se aplica ninguna migración con `ScanInCallingAssembly()` | Escanea el ensamblado que llama al método, que puede no ser el de las migraciones | Usar `ScanIn(typeof(UnaMigracion).Assembly)` |
| `Run()` falla sin haber llamado a `ScanIn…` | No hay ensamblados para escanear | Llamar a un método `ScanIn…` antes de `Run` |
| `ArgumentException` al crear un `*DbManager` | La cadena de conexión no tiene formato válido (por ejemplo, un valor con `;` sin comillas) | Entrecomillar el valor o generar la cadena con `DatabaseAccessPointFactory` |
| `InvalidOperationException` en `Reset()` | La cadena no tiene `Database` (ni `Initial Catalog`) | Agregar la base a la cadena |
| `MySqlDbManager.ListDatabases()` devuelve una lista vacía | Limitación conocida: escribe los nombres en la consola y no los agrega a la lista | Consultar `SHOW DATABASES` directamente |

## Qué no hacer

- No pasar datos de usuario a `Execute`, `MultipleNonQueryOptimizer.Add` ni a los nombres de base: el SQL se envía tal cual, sin parámetros.
- No usar `Reset()` contra bases productivas: elimina y recrea la base de datos.
- No guardar `ConnectionString` ni `Security.Password` en `appsettings.json` versionado.
- No usar `MultipleNonQueryOptimizer` con sentencias de más de 4096 caracteres: lanza una excepción.

## Cambios

Ver [CHANGELOG.md](CHANGELOG.md).
