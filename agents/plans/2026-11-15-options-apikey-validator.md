---
title: ApiKeyValidator con Options
status: proposed
created: 2026-11-15
updated: 2026-11-15
summary: ApiKeyAuthenticationOptions y registro Action<TOptions>; obsoleto IConfiguration.
---

## Contexto

agents/rules/conventions.md; paquete DS.Foundation.Authentication.

## Pasos

- [ ] Crear ApiKeyAuthenticationOptions y extensión AddApiKeyAuthentication(Action<...>)
- [ ] ApiKeyValidator(IOptions<...>); marcar [Obsolete] ctor IConfiguration
- [ ] README, CHANGELOG, PublicAPI.Unshipped; bump patch Authentication
- [ ] Tests en AuthenticationConfigurationTests

## Riesgos e impacto

Consumidores deben configurar options; ctor anterior hasta major.

## Validación

dotnet build DS.Foundation.sln -c Release; tests unitarios
