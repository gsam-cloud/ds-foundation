---
title: FluentMigratorUpdater robustez
status: proposed
created: 2026-11-15
updated: 2026-11-15
summary: Console provider, dispose, ScanIn.
---

## Contexto

Roadmap fases 6-7.

## Pasos

- [ ] Corregir leaks y ScanInAllAssemblies
- [ ] Obsoleto ScanInExecutingAssembly ya hecho
- [ ] Bump paquete afectado
- [ ] CHANGELOG

## Riesgos e impacto

Según ítem: comportamiento o seguridad.

## Validación

dotnet test Category!=Integration
