---
title: Rollout JWT ValidIssuers / DS.Security
status: proposed
created: 2026-11-15
updated: 2026-11-15
summary: Orden deploy consumidor antes emisor.
---

## Contexto

Roadmap JWT lista de repos.

## Pasos

- [ ] Actualizar AspNetCore a 8.4.3+ donde aplica
- [ ] Agregar ValidIssuers en config
- [ ] ds-security último en emitir nuevo issuer

## Riesgos e impacto

Tokens rechazados si orden incorrecto.

## Validación

Checklist markdown en plan; marcar [ ] por repo
