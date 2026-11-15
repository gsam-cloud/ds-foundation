---
title: CrmTest sin secretos en el repositorio
status: proposed
created: 2026-11-15
updated: 2026-11-15
summary: Eliminar contraseñas del código aunque esté en Skip.
---

## Contexto

WebApiClientTests.CrmTest.

## Pasos

- [ ] Quitar credenciales hardcodeadas
- [ ] Leer de environment/user secrets en test Integration
- [ ] Documentar nombres de variables en testing.md

## Riesgos e impacto

Baja si el test no corre por defecto.

## Validación

rg contraseñas en DS.Foundation.Test
