---
title: Eliminar DS.Foundation.Authentication.NetFramework
status: proposed
created: 2026-11-15
updated: 2026-11-15
summary: Quitar placeholder vacío de la solución.
---

## Contexto

agents/rules/packages.md.

## Pasos

- [ ] Quitar proyecto de DS.Foundation.sln
- [ ] Eliminar carpeta DS.Foundation.Authentication.NetFramework
- [ ] Actualizar packages.md si el inventario cambia

## Riesgos e impacto

Referencias externas al .csproj.

## Validación

dotnet build DS.Foundation.sln
