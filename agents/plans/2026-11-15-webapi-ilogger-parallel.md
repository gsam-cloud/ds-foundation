---
title: ILogger en WebApi junto a IWebApiLogger
status: proposed
created: 2026-11-15
updated: 2026-11-15
summary: conventions.md; no reemplazar FileSystem/Memory loggers.
---

## Contexto

Roadmap fase 5.

## Pasos

- [ ] Añadir ILogger en rutas nuevas o paralelas
- [ ] Documentar README
- [ ] Sin quitar loggers legacy

## Riesgos e impacto

Doble logging si el host configura ambos.

## Validación

Tests WebApi
