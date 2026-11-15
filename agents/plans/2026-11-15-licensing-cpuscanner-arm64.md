---
title: Licenciamiento: CPUScanner seguro
status: proposed
created: 2026-11-15
updated: 2026-11-15
summary: VirtualAlloc y ARM64.
---

## Contexto

docs/roadmap.md prioridad alta (migrado).

## Pasos

- [ ] Detectar arquitectura; fallback estable
- [ ] No ejecutar shellcode si no es x64/x86 soportado
- [ ] Tests

## Riesgos e impacto

Posible breaking en TFM.

## Validación

dotnet build; tests
