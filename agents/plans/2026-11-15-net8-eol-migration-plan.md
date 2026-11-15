---
title: Plan migración .NET 10
status: proposed
created: 2026-11-15
updated: 2026-11-15
summary: EOL .NET 8 (2026-11-10); net8 packages.
---

## Contexto

docs/roadmap.md prioridad alta (migrado).

## Pasos

- [ ] Documentar decisión multitarget vs net10 only
- [ ] Authentication.AspNetCore, WebApp, Test
- [ ] Actualizar dependencias Microsoft.*
- [ ] Ejecutar en plan separado por paquete

## Riesgos e impacto

Posible breaking en TFM.

## Validación

dotnet build; tests
