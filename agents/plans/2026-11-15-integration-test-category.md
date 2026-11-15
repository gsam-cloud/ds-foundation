---
title: Política Category=Integration
status: proposed
created: 2026-11-15
updated: 2026-11-15
summary: Unificar tests que tocan red o secretos.
---

## Contexto

agents/rules/testing.md; roadmap fase 4.

## Pasos

- [ ] Inventariar tests con URLs o credenciales
- [ ] Añadir [Trait("Category", "Integration")] o Skip con motivo
- [ ] Actualizar testing.md con variables de entorno

## Riesgos e impacto

Ninguno.

## Validación

dotnet test --filter Category!=Integration
