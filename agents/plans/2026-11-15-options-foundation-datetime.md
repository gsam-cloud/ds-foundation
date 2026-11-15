---
title: SystemDateTimeProviderService con Options
status: proposed
created: 2026-11-15
updated: 2026-11-15
summary: FoundationDateOptions; obsoleto IConfiguration System:Date.
---

## Contexto

agents/rules/conventions.md; DS.Foundation.

## Pasos

- [ ] Definir FoundationDateOptions (TODAY, HOY, yyyy-MM-dd)
- [ ] Nuevo ctor IOptions<FoundationDateOptions>; obsoleto IConfiguration
- [ ] README DS.Foundation; tests ServicesAndOptionsTests
- [ ] Bump patch DS.Foundation + CHANGELOG

## Riesgos e impacto

Apps deben services.Configure<FoundationDateOptions> antes de resolver el servicio.

## Validación

dotnet test filter Category!=Integration
