---
title: XML docs completos: DS.Foundation.Authentication.AspNetCore
status: proposed
created: 2026-11-15
updated: 2026-11-15
summary: XmlDocumentationComplete=true para DS.Foundation.Authentication.AspNetCore (ola 2).
---

## Contexto

Roadmap fase 2; Solo documentación en superficie JWT permitida.

## Pasos

- [ ] Completar XML en miembros públicos
- [ ] Corregir warnings CS1570/CS1584 en el paquete
- [ ] Fijar <XmlDocumentationComplete>true</XmlDocumentationComplete> en el .csproj
- [ ] CHANGELOG patch del paquete

## Riesgos e impacto

CS1591 pasa a error para ese paquete.

## Validación

dotnet build DS.Foundation.Authentication.AspNetCore.csproj sin NoWarn CS1591 efectivo
