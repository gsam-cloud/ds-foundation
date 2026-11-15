---
title: Path traversal en uploads y logs
status: proposed
created: 2026-11-15
updated: 2026-11-15
summary: SaveToTemp y FileSystemWebApiLogger.
---

## Contexto

docs/roadmap.md prioridad alta (migrado).

## Pasos

- [ ] Path.GetFileName y validar ruta dentro del directorio base
- [ ] Tests
- [ ] DS.Foundation + WebApi CHANGELOG

## Riesgos e impacto

Posible breaking en TFM.

## Validación

dotnet build; tests
