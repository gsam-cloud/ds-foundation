---
title: Eliminar DS.Foundation.Data.FluentMigrator
status: proposed
created: 2026-11-15
updated: 2026-11-15
summary: Proyecto abandonado, fuera de la solución.
---

## Contexto

Migrado a DS.Foundation.Data.

## Pasos

- [ ] Borrar carpeta DS.Foundation.Data.FluentMigrator
- [ ] Actualizar agents/rules/packages.md
- [ ] Plan manual: deprecar paquete en nuget.org si aplica

## Riesgos e impacto

Consumidores del paquete huérfano en NuGet.

## Validación

dotnet build
