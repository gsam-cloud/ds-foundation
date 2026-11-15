---
title: Tests JWT fuera de área restringida
status: proposed
created: 2026-11-15
updated: 2026-11-15
summary: ApiKey filter, HS512, anónimo.
---

## Contexto

Roadmap fase 7; sin cambiar JWT core sin pedido.

## Pasos

- [ ] Tests ApiKeyAuthorizationFilter
- [ ] Tests rechazo algoritmos no HS256 si ya soportado
- [ ] UserToken anónimo

## Riesgos e impacto

Solo tests; código JWT solo si falta hook.

## Validación

dotnet test
