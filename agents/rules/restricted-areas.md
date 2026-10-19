# Restricted areas

Do not change behavior or public signatures in these areas unless the user explicitly asks for that specific change. Adding or fixing XML docs and README content about them is allowed.

## JWT

- `JsonWebTokenService`, `UserToken`, `UserTokenMapper`, `JwtAuthenticationOptions`, `JwtTokenValidation`, `AddJwtAuthentication`, and everything under `JwtBearerAuthentication/` in `DS.Foundation.Authentication` and `DS.Foundation.Authentication.AspNetCore`.
- Context: DS.Security, the team's identity microservice, issues tokens through `JsonWebTokenService`, so issuing JWTs stays in this library. Tokens are signed with HMAC and each DS.Security deployment has its own key, shared with the applications that trust it.
- The JWT registration extensions read `IConfiguration`; they are exempt from the `Action<Options>` migration in `conventions.md` until the user plans that change.

## Cryptography

- `CryptographyOptions` and `DsCryptographyService`.
- `CryptographyOptions` keeps default `Key` and `InitializationVector` values in code only so applications can decrypt data encrypted before 8.4.0. Since 8.4.0, `DsCryptographyService` requires both values in `System:Cryptography` and throws if they are missing or invalid; it never falls back to the defaults. Do not reintroduce a fallback or remove the defaults without an explicit request.
