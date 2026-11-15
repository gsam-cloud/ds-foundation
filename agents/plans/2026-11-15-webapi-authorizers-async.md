---
title: Autorizadores WebApi usan SendAsJsonAsync
status: proposed
created: 2026-11-15
updated: 2026-11-15
summary: Quitar CS0618 internos en Bearer/Simple/OAuth2.
---

## Contexto

Roadmap fase 6 / chat.

## Pasos

- [ ] WebApiBearerAuthorizer, WebApiSimpleAuthorizer, WebApiOAuth2Authorizer: await SendAsJsonAsync
- [ ] Sin cambio de contrato público
- [ ] Bump patch WebApi
- [ ] Validar con dotnet test

## Riesgos e impacto

Cambio de comportamiento visible en logs.

## Validación

Revisión manual de salida de logger en test
