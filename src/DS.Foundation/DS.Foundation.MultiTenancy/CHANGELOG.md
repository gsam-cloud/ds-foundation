# Changelog - DS.Foundation.MultiTenancy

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

### Documentación

- XML docs completos en los tipos públicos y `XmlDocumentationComplete` activado.
- README: validación, excepciones y contratos reservados de la Etapa B.

## 9.0.0 - 2026-11-15

### Agregado

- `ITenantContext`, validación de `tenant_code`, excepciones `TenantMissingException` / `InvalidTenantCodeException`.
- Contratos reservados `ITenantCatalogClient` e `ITenantConnectionProvider` (Etapa B).