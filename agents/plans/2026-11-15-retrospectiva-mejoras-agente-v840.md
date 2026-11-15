---
title: Retrospectiva mejoras agente (rama v8.4.0)
status: done
created: 2026-11-15
updated: 2026-11-15
summary: Test SIG local, PublicAPI Shipped y obsolescencia sync WebApi 8.4.3.
---

## Contexto

Mejoras acordadas en sesión 2026-11-15; commit 016cbb6 en v8.4.0.

## Pasos

- [ ] WebApiClientTests: LocalHttpServer sin red ni token real
- [ ] PublicAPI.Shipped: WebApi 8.4.2, Data 8.4.3
- [ ] WebApi 8.4.3: Obsolete sync, ExecuteAsync/SendAsJsonAsync, ISystemNotifier.SendMessageAsync

## Riesgos e impacto

Ninguno; ya integrado.

## Validación

dotnet build y dotnet test --filter Category!=Integration -c Release
