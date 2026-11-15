---
title: Redactar datos sensibles en logs WebApi
status: proposed
created: 2026-11-15
updated: 2026-11-15
summary: Authorization y cuerpos con credenciales.
---

## Contexto

Roadmap fase 6 / chat.

## Pasos

- [ ] Enmascarar headers/cuerpos en WebApiLogEvent según política
- [ ] Documentar en README
- [ ] Tests de registro
- [ ] Validar con dotnet test

## Riesgos e impacto

Cambio de comportamiento visible en logs.

## Validación

Revisión manual de salida de logger en test
