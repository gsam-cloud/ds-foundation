---
title: DataFileHttpUploader async (DS.Foundation)
status: proposed
created: 2026-11-15
updated: 2026-11-15
summary: Mismo patrón que HttpDataFileUploader WebApi.
---

## Contexto

Roadmap fase 6 / chat.

## Pasos

- [ ] Exponer SendAsync/Upload async sin bloquear
- [ ] Obsolete sync si es público
- [ ] Tests DataIntegration
- [ ] Bump DS.Foundation
- [ ] Validar con dotnet test

## Riesgos e impacto

Cambio de comportamiento visible en logs.

## Validación

Revisión manual de salida de logger en test
