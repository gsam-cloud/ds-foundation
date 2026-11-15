---
title: Hash thread-safe
status: proposed
created: 2026-11-15
updated: 2026-11-15
summary: Effortless/Hash.cs instancia compartida.
---

## Contexto

docs/roadmap.md prioridad alta (migrado).

## Pasos

- [ ] Instanciar algoritmo por llamada en Hash
- [ ] Tests concurrencia EffortlessBytesTests
- [ ] Bump DS.Foundation

## Riesgos e impacto

Posible breaking en TFM.

## Validación

dotnet build; tests
