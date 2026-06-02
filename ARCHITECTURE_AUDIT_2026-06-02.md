# Analisis Integral de la Solucion DS.Foundation

Fecha: 2026-06-02  
Alcance: `src/DS.Foundation`  
Objetivo: dejar persistido un diagnostico tecnico para ejecutar mejoras por fases.

## Hallazgos Priorizados

### Critico

- **Secretos expuestos en tests**
  - Evidencia: `src/DS.Foundation/DS.Foundation.Test/WebApiClientTests.cs`, `src/DS.Foundation/DS.Foundation.Test/appsettings.json`
  - Impacto: riesgo de compromiso de credenciales, abuso de APIs y fuga de datos.
  - Recomendacion: mover secretos a User Secrets/variables de entorno, rotar credenciales y agregar secret scanning en CI.

- **Manejo de errores fragil en cliente HTTP**
  - Evidencia: `src/DS.Foundation/DS.Foundation.WebApi/WebApiClient/WebApiClient.cs`
  - Impacto: fallos silenciosos, estados invalidos aguas abajo, troubleshooting complejo.
  - Recomendacion: no suprimir excepciones de transporte; usar resultado tipado o excepcion enriquecida; validar status/content antes de deserializar.

### Alto

- **Sin gobernanza central de dependencias/versiones**
  - Evidencia: ausencia de `Directory.Packages.props`, `Directory.Build.props`, `global.json`.
  - Impacto: deriva de versiones, builds no reproducibles, conflictos transitivos.
  - Recomendacion: centralizar versiones y reglas de build.

- **Versionado desalineado entre paquetes de la familia**
  - Evidencia: versiones distintas entre `Authentication`, `Data`, `WebApi`, `Foundation`, etc.
  - Impacto: riesgo de incompatibilidad binaria y confusion para consumidores NuGet.
  - Recomendacion: definir release train (version unificada) o documentar estrategia de versionado independiente.

- **SQL dinamico y operaciones destructivas en DbManagers**
  - Evidencia: `SqlServerDbManager`, `MySqlDbManager`, `PostgresDbManager`.
  - Impacto: vector de SQL injection y riesgo operativo por `DROP/CREATE DATABASE`.
  - Recomendacion: parametrizacion y separacion entre operaciones runtime y administrativas.

- **Parseo fragil de connection strings**
  - Evidencia: `src/DS.Foundation/DS.Foundation.Data/Database/AbstractDbManager.cs`
  - Impacto: errores con valores complejos (ej. passwords con `=`).
  - Recomendacion: usar `DbConnectionStringBuilder` por proveedor.

- **API Key basica**
  - Evidencia: `src/DS.Foundation/DS.Foundation.Authentication/ApiKeyAuthentication/ApiKeyValidator.cs`
  - Impacto: sin rotacion, expiracion, revocacion ni auditoria.
  - Recomendacion: key ring (id/hash/estado/expiracion), revocacion y observabilidad.

### Medio

- **Testing insuficiente para libreria enterprise**
  - Evidencia: baja cantidad de tests y mezcla de unit/integration.
  - Impacto: baja deteccion de regresiones.
  - Recomendacion: separar unit/integration, mock de HTTP, mejorar cobertura de rutas criticas.

- **Patrones bloqueantes**
  - Evidencia: usos de `.GetAwaiter().GetResult()` y `Thread.Sleep`.
  - Impacto: degradacion bajo carga y menor throughput.
  - Recomendacion: async end-to-end y politicas de resiliencia.

- **Riesgo de logging sensible**
  - Evidencia: logging de headers/body completos.
  - Impacto: posible fuga de tokens/PII.
  - Recomendacion: redaccion de campos sensibles y niveles por entorno.

- **Proyecto placeholder**
  - Evidencia: `src/DS.Foundation/DS.Foundation.Authentication.NetFramework/Class1.cs`
  - Impacto: ruido tecnico.
  - Recomendacion: completar alcance o remover/archivar.

### Bajo

- **Sin control formal de compatibilidad de API publica**
  - Evidencia: no hay baseline de API o package validation visible.
  - Impacto: breaking changes no detectados.
  - Recomendacion: agregar validacion de API en CI.

- **Metadatos NuGet incompletos/no homogeneos**
  - Evidencia: csproj sin metadata centralizada uniforme.
  - Impacto: menor trazabilidad y gobernanza de releases.
  - Recomendacion: centralizar metadata en `Directory.Build.props`.

## Fortalezas Detectadas

- Buena separacion por paquetes de dominio (`Data`, `Authentication`, `WebApi`, etc.).
- Empaquetado NuGet por modulo.
- Mejora reciente positiva en seguridad JWT (validaciones robustas y opciones configurables).

## Roadmap Propuesto

### Quick Wins (1-2 dias)

1. Remover secretos del repo y rotar credenciales.
2. Aislar tests de integracion externa.
3. Corregir bug en `MySqlDbManager.ListDatabases` (no agrega resultados).
4. Redactar campos sensibles en logs.

### Corto Plazo (1-2 semanas)

1. Incorporar `Directory.Packages.props`, `Directory.Build.props`, `global.json`.
2. Establecer estrategia de versionado coherente para toda la familia.
3. Endurecer `WebApiClient` (errores explicitos, contratos claros, async).
4. CI base con build/test/secret scanning/package validation.

### Mediano Plazo (1-2 meses)

1. Rediseñar capa `Data` para separar acceso runtime de tareas administrativas.
2. Fortalecer API Key (rotacion, expiracion, revocacion, auditoria).
3. Introducir validacion automatica de compatibilidad de API publica.
4. Plan de modernizacion controlado de componentes legacy.

## No Tocar Ahora

- Migracion completa de todos los paquetes a `net8.0` antes de estabilizar seguridad/CI/versionado.
- Reescritura total de modulos legacy sin cobertura de tests.
- Introducir patrones adicionales (MediatR/CQRS) antes de resolver deuda base de confiabilidad.

## Criterio de Reapertura de Este Plan

- Retomar por orden de severidad: Critico -> Alto -> Medio.
- Ejecutar mejoras en lotes pequenos y versionables.
- En cada lote: cambios + pruebas + notas de migracion para consumidores.
