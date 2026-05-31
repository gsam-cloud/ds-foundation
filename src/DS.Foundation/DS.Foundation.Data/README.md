# DS.Foundation.Data

Capa de datos y migraciones.

## Target framework

`netstandard2.0`

## Incluye

- `AbstractDbManager` y managers para SQL Server, MySQL y PostgreSQL
- `FluentMigratorUpdater` y metadatos de versión
- Entidades Dapper / NHibernate base

## Motores

Definidos en build con `USE_MSSQL`, `USE_MYSQL`, `USE_PGSQL`, `USE_SQLITE`.

## Dependencias

- DS.Foundation
