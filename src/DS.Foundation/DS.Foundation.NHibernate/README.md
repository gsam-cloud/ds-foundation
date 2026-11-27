# DS.Foundation.NHibernate

Registra una `ISessionFactory` y una `ISession` de NHibernate en el contenedor de DI a partir de un `DatabaseAccessPointOptions`, y ofrece una clase base para lógica de negocio que trabaja con una sesión.

- Target framework: `netstandard2.0`.
- Dependencias: `DS.Foundation`, `DS.Foundation.Data`, `NHibernate` 5.6.

## Instalación

```xml
<PackageReference Include="DS.Foundation.NHibernate" Version="9.0.3" />
```

## Registro

```csharp
using DS.Foundation.Configuration;
using DS.Foundation.Configuration.Options;
using DS.Foundation.NHibernate;

builder.Services.AddNHibernate(new DatabaseAccessPointOptions
{
    Engine = DbEngine.PostgreSQL,
    ConnectionString = connectionString,
});
```

`AddNHibernate` registra:

| Servicio | Ciclo de vida |
|---|---|
| `ISessionFactory` | singleton (se construye al llamar a `AddNHibernate`) |
| `ISession` | scoped (`OpenSession()` por scope) |
| `SessionWrapper` | scoped |

`SessionFactoryWrapper` y `NHibernateBusinessLogicManager` no se registran: créelos o regístrelos usted.

## Configuración

| Propiedad de `DatabaseAccessPointOptions` | Uso |
|---|---|
| `Engine` | `SqlServer` (dialecto `MsSql2008Dialect`) o `PostgreSQL` (`PostgreSQLDialect`). Otros motores no configuran dialecto ni conexión. |
| `ConnectionString` | Cadena de conexión de ADO.NET. |

Con PostgreSQL, el SQL generado se escribe en la consola (`LogSqlInConsole`).

## Uso

```csharp
public class PedidosManager : NHibernateBusinessLogicManager
{
    public PedidosManager(ISession session, ILogger<PedidosManager> logger) : base(session, logger) { }

    public void Guardar(Pedido pedido)
    {
        using (var tx = BeginTransaction())
        {
            GetSession().SaveOrUpdate(pedido);
            tx.Commit();
        }
    }
}
```

## Errores frecuentes

| Síntoma | Causa | Solución |
|---|---|---|
| `MappingException: No persister for: …` | `AddNHibernate` solo agrega los mapeos del ensamblado DS.Foundation.NHibernate, no los de su aplicación | Construir su propia `Configuration` con sus mapeos y registrar la `ISessionFactory` manualmente |
| Error al construir la `ISessionFactory` con MySQL u otro motor | Solo SQL Server y PostgreSQL configuran dialecto y conexión | Usar uno de esos motores o configurar NHibernate manualmente |

## Qué no hacer

- No inyectar `ISession` en servicios singleton: la sesión es scoped.
- No dejar `LogSqlInConsole` activo en producción con PostgreSQL si el SQL contiene datos sensibles; hoy no se puede desactivar desde opciones.

## Cambios

Ver [CHANGELOG.md](CHANGELOG.md).
