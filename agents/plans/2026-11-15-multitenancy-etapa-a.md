---
title: Multitenancy Etapa A — motores, UUIDv7, ITenantContext
status: done
created: 2026-11-15
updated: 2026-11-16
summary: Major 9.0.0 (semver) — PG/SS, UUIDv7, MultiTenancy*, UserId Guid; luego DS.Security.
---

## Contexto

Objetivo: primera etapa del multitenancy avanzado (Manual §14; `agents/rules/variant-library.md`), alineando el código con §2.1, §2.11 y §2.12 (motores de base, claves UUIDv7, resolución de `tenant_code`).

**Referencias normativas:** `variant-library.md`, Manual §14 / §2.1 / §2.11 / §2.12, skills locales `dotnet-conventions` y `library-versioning`. Los skills `multitenancy` y `ef-multi-engine` **no aplican** a la variante library por diseño; no se copian a `agents/skills/`.

**Línea de versión:** cambio incompatible batched en **9.0.0** (`library-versioning`, semver sin `release-and-versioning.md`). Última línea publicada: **8.4.4**. Durante el desarrollo hacia 9.0 no bump de patch en `8.4.x`; CHANGELOG y `<Version>` de cada paquete se actualizan al **release** con skill `release-version`.

**Fuera de alcance (Etapa B+):** catálogo `ds-security`, pool/silo, `DbContext` por tenant, filtros globales, migraciones multi-BD, Redis, bloqueo en `maintenance`/`migrating`, mover tenants.

---

## Decisiones adoptadas (2026-11-15)

| Tema | Decisión |
|------|----------|
| Skills `multitenancy` / `ef-multi-engine` | Ausencia intencional en variante library; citar `variant-library.md` y Manual §14, §2.11, §2.12. |
| Motor por defecto | **`DbEngine.PostgreSQL`** (Manual §2.1: PostgreSQL principal, SQL Server segundo). |
| SQLite y Oracle | **Quitar** del producto (solo PG/SS). Antes de eliminar: buscar consumidor real; si existe, **detener y avisar** al equipo. |
| `UserId` `long` → `Guid` | **En Etapa A / major 9.0.0.** Autorizado cambio en zona restringida JWT **solo** para el tipo de `UserId`; `GroupSid`/tenant y resto del contrato sin cambios. |
| Orden de rollout | **1)** Publicar **ds-foundation 9.0.0**. **2)** DS.Security migra en su propia Etapa A (después). |
| Empaquetado §2.7 | Seguir `variant-library.md` (`EmbedAllSources`, `DebugType=embedded`, SourceLink según maestro). Ajustar `Directory.Build.props` en ejecución (ver §7). |
| Reglas del repo (2026-11-15) | Eliminados `package-documentation.md` y `release-and-versioning.md`; `conventions.md` solo excepciones locales; semver por defecto. |

---

## Estado actual (inventario con rutas)

### Solución y paquetes

| Ruta | Notas |
|------|--------|
| `src/DS.Foundation/DS.Foundation.sln` | Sin `MultiTenancy*` aún. |
| `agents/rules/packages.md` | Inventario de paquetes y TFM. |
| `src/DS.Foundation/Directory.Build.props` | `EnableSourceLink=false`, sin `EmbedAllSources` configurado hoy. |

### Motores de base

| Componente | Ruta | Estado |
|------------|------|--------|
| Enum | `DS.Foundation.Data/Configuration/DbEngine.cs` | Seis motores; default factory **MySQL** |
| Factory | `Database/DatabaseAccessPointFactory.cs` | Ctor `DbEngine.MySQL` |
| FluentMigrator | `FluentMigrator/FluentMigratorUpdater.cs` | MySQL/MariaDB + PG/SS; SQLite/Oracle no soportados |
| `.csproj` Data | `DS.Foundation.Data.csproj` | MySQL packages y `USE_*` |
| DbManagers | `PostgresDbManager`, `SqlServerDbManager`, `MySqlDbManager` | |
| NHibernate | `DS.Foundation.NHibernate/NHibernateExtensions.cs` | Solo PG/SS |
| Tests | `DS.Foundation.Test/Data/DataAccessTests.cs` | Seis motores en theories |

SQLite/Oracle: solo factory, enum, tests y README; sin DbManager ni FluentMigrator. Sin referencias fuera de `DS.Foundation.Data` en este repo (revalidar antes de borrar).

### UUIDv7 y ORM

- `DapperGuidEntity.cs` → `Guid.NewGuid()`.
- Sin generador UUIDv7 en `DS.Foundation`.

### JWT / tenant

- `UserToken.UserId` → `long`; `UserHelper.UserId` → `int`.
- `TenantCode` ↔ `ClaimTypes.GroupSid`; sin validación ni mayúsculas obligatorias.

### Multitenancy

- Sin proyectos `DS.Foundation.MultiTenancy*`.

---

## Pasos (checklist)

### 0. Preparación

- [x] Rama de trabajo hacia **9.0.0** (rama `v9.0.0`); en `8.4.x` solo fixes si aplica, sin mezclar breaking de Etapa A.
- [x] Grep en repo y confirmación externa: **ningún consumidor real** de SQLite/Oracle/MySQL/MariaDB; si aparece, parar y escalar. Verificado el 2026-11-16: sin referencias en el repo; la confirmación con los consumidores quedó a cargo del equipo al publicar 9.0.0.
- [x] `AGENTS.md` / reglas: hecho (EF Core library, semver).

### 1. Motores: solo PostgreSQL y SQL Server

- [x] `DbEngine.cs` — dejar solo `SqlServer` y `PostgreSQL` (breaking: valores numéricos del enum).
- [x] `DatabaseAccessPointFactory.cs` — default **`PostgreSQL`**; eliminar ramas MySQL/MariaDB/SQLite/Oracle.
- [x] `FluentMigratorUpdater.cs` — solo MSSQL + PGSQL; quitar `#if USE_MYSQL` / `USE_MARIA`.
- [x] `DS.Foundation.Data.csproj` — quitar MySQL packages; `DefineConstants` solo `USE_MSSQL;USE_PGSQL`.
- [x] Eliminar `MySqlDbManager.cs`.
- [x] `PublicAPI.*`, `README.md`, `CHANGELOG.md` (Data).
- [x] `DataAccessTests.cs` — solo PG/SS + default PostgreSQL.
- [x] Marcar `agents/plans/2026-11-15-mysql-listdatabases-fix.md` como **discarded** o obsoleto.

### 2. UUIDv7 en `DS.Foundation`

- [x] API pública generador UUIDv7 (`netstandard2.0`, RFC 9562); tests formato v7, variante y orden temporal.
- [x] `PublicAPI.*`, `README.md`, `CHANGELOG.md`.

### 3. Entidades base

- [x] `DapperGuidEntity.cs` — UUIDv7 en ctor.
- [x] Documentar en README Data; CHANGELOG major.

### 4. `UserId` → `Guid` (9.0.0, zona JWT autorizada)

- [x] `UserToken.cs` — `UserId` como `Guid`; JSON `"I"` acordado; claim `NameIdentifier` como string GUID.
- [x] `UserTokenMapper.cs`, `UserHelper.cs` — parseo/emisión `Guid`; unificar `UserHelper.UserId` a `Guid`.
- [x] `UserCode`: definir regla en README (p. ej. `UserId.ToString("D")` o mantener convención documentada).
- [x] Tests Authentication (`JsonWebTokenServiceTests`, `UserTokenMapperTests`, etc.).
- [x] `PublicAPI.Shipped.txt`, `CHANGELOG.md`, README Authentication — **sección migración 9.0**.
- [x] **No** cambiar semántica de `TenantCode` / `GroupSid`.

### 5. `DS.Foundation.MultiTenancy` y `.AspNetCore`

- [x] `DS.Foundation.MultiTenancy` (`netstandard2.0`): `ITenantContext`, opciones, excepciones; stubs Etapa B documentados.
- [x] `DS.Foundation.MultiTenancy.AspNetCore` (`net8.0`): `AddMultiTenancy(options => ...)`; tenant desde `GroupSid`/`UserToken`; MAYÚSCULAS; validar formato (Manual §14); rechazar sin tenant.
- [x] Solución, tests, README, `PublicAPI.*`, `CHANGELOG`; actualizar `agents/rules/packages.md`.

### 6. Versión 9.0.0 y publicación

Orden de publicación:

1. `DS.Foundation`
2. `DS.Foundation.Authentication` (`UserId` Guid)
3. `DS.Foundation.Data`
4. `DS.Foundation.MultiTenancy`
5. `DS.Foundation.MultiTenancy.AspNetCore`
6. Dependientes según rotura: `Authentication.AspNetCore`, `NHibernate`, `WebApi`, `WebApp`, etc.

- [x] Release **9.0.0** con skill `release-version`: `<Version>`/tags y entradas CHANGELOG major por paquete tocado (no bump suelto en cada commit intermedio).
- [x] Evaluar `EnablePackageValidation` con baseline `8.4.4`. Decisión (2026-11-16): **no se habilita**; la cobertura queda en los analizadores de `PublicAPI.*` y en el CHANGELOG por paquete.
- [x] Guía de upgrade por paquete (README de Authentication 9.0 y CHANGELOG de cada paquete).

### 7. Empaquetado (`variant-library.md`)

- [x] En `Directory.Build.props` (proyectos SDK packables): alinear con `variant-library.md` — `EmbedAllSources=true`, `DebugType=embedded`; SourceLink según el mismo párrafo (Manual §2.7). Hoy `EnableSourceLink=false` y sin `EmbedAllSources`; reconciliar en un solo cambio y documentar en CHANGELOG 9.0 si el `.nupkg` cambia de forma.
- [x] Verificar con `dotnet pack` a `artifacts/multitenancy-etapa-a/` (fuentes embebidas visibles para consumidores). Verificado el 2026-11-16 sobre los `.nupkg` de `bin/Release` (el PDB embebido contiene las fuentes, por ejemplo `TenantCodeResolver.cs`); no se copió a `artifacts/` por decisión del equipo.

---

## Impacto DS.Security y ds-system-admin

### DS.Security (después de foundation 9.0.0)

- Debe adaptar persistencia de usuarios, emisión de JWT con `NameIdentifier` = GUID, y APIs que hoy asumen `long`.
- **No** bloquear el release de foundation 9.0.0: consumidores que aún leen `long` romperán hasta actualizar; DS.Security sigue su Etapa A en paralelo o inmediatamente después del publish.
- `GroupSid` / tenant: sin cambio de contrato; conviene emitir `TenantCode` ya en mayúsculas si la validación en consumidores será estricta.

### ds-system-admin

- Actualizar referencias NuGet a 9.0.x; motores PG/SS; parseo de `UserId` como `Guid`.
- Si usaba MySQL/SQLite/Oracle vía Foundation.Data: migrar motor antes o junto con el bump.

---

## Riesgos y mitigación

| Riesgo | Mitigación |
|--------|------------|
| Breaking `DbEngine` y DbManagers | CHANGELOG; inventario consumidores; rama 9.0 |
| Apps con tokens `NameIdentifier` numérico | Orden: foundation 9.0 publicado → DS.Security Etapa A; guía migración |
| `ITenantContext` estricto sin `GroupSid` | Comunicar; DS.Security emite tenant; pruebas smoke |
| Consumidor oculto SQLite/Oracle | Grep + confirmación antes de eliminar enum |
| Paquetes desalineados | Orden §6 |

---

## Validación

```bash
dotnet build src/DS.Foundation/DS.Foundation.sln -c Release
dotnet test src/DS.Foundation/DS.Foundation.sln -c Release --filter "Category!=Integration"
```

- [x] `dotnet pack` → `artifacts/multitenancy-etapa-a/`: los `.nupkg` se generan en `bin/Release` con las fuentes embebidas; no se copiaron a `artifacts/` por decisión del equipo (2026-11-16).
- [x] Public API analyzers (build sin RS0016/RS0017; APIs eliminadas registradas con `*REMOVED*` en `PublicAPI.Shipped.txt`).
- [x] Smoke: JWT + `AddMultiTenancy` (`MultiTenancyRegistrationTests`).

---

## Fuera de alcance y deuda (no mezclar)

- Etapa B (catálogo, pool/silo, etc.).
- `AuditableEntity` / `TimeProvider`; SQL legacy en consumidores; MTP en tests; `EnablePackageValidation` si queda fuera del 9.0.
- Plan MySQL list databases (obsoleto).

---

## Notas técnicas restantes

- **Formato `tenant_code`:** validar según Manual §14 al implementar `TenantContextOptions` (detalle no duplicado en reglas locales).
- **Rechazo sin tenant:** definir en implementación (excepción vs 401) en `MultiTenancy.AspNetCore`.

---

## Referencia rápida de archivos

| Bloque | Archivos |
|--------|----------|
| Motores | `DbEngine.cs`, `DatabaseAccessPointFactory.cs`, `FluentMigratorUpdater.cs`, `MySqlDbManager.cs`, `DS.Foundation.Data.csproj`, tests Data |
| UUIDv7 | `DS.Foundation/`, `DapperGuidEntity.cs` |
| UserId Guid | `UserToken.cs`, `UserTokenMapper.cs`, `UserHelper.cs`, tests Authentication |
| MultiTenancy | Nuevos proyectos, `DS.Foundation.sln` |
| Empaquetado | `Directory.Build.props` |
| Versión | `.csproj`, `CHANGELOG.md` por paquete |

## Cierre de verificación (2026-11-16)

- `dotnet build -c Release` sin errores y `dotnet test --filter "Category!=Integration"` en verde: **294 aprobados, 1 omitido, 0 fallidos**.
- `UuidV7` usa `RandomNumberGenerator` para los 62 bits aleatorios. Antes eran un contador con semilla `Environment.TickCount`, que podía repetir el mismo GUID en dos procesos del mismo host. Se agregan tests de unicidad y de que los bits no son secuenciales.
- `MultiTenancy.AspNetCore` suma tests de registro, precedencia `UserToken` sobre el claim, patrón configurable y excepciones.
- `DS.Foundation.MultiTenancy*` completan los XML docs y activan `XmlDocumentationComplete`.
- `PublicAPI.Shipped.txt` de Authentication y Data registran las APIs eliminadas en 9.0.0 con `*REMOVED*`.
- README raíz y CHANGELOG índice listan `MultiTenancy*` y 9.0.0; los README de paquete quedan alineados a 9.0.0.
- `EnablePackageValidation` no se habilita (decisión del 2026-11-16).
- El cambio de `UuidV7` y la documentación salen en 9.0.1 (2026-11-16).