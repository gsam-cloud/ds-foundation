# Restricted areas

Do not change behavior or public signatures in these areas unless the user explicitly asks for that specific change. Adding or fixing XML docs and README content about them is allowed.

## JWT

- `JsonWebTokenService`, `UserToken`, `UserTokenMapper`, `JwtAuthenticationOptions`, `JwtTokenValidation`, `AddJwtAuthentication`, and everything under `JwtBearerAuthentication/` in `DS.Foundation.Authentication` and `DS.Foundation.Authentication.AspNetCore`.
- Context: DS.Security, the team's identity microservice, issues tokens through `JsonWebTokenService`, so issuing JWTs stays in this library. Tokens are signed with HMAC and each DS.Security deployment has its own key, shared with the applications that trust it.
- The JWT registration extensions read `IConfiguration`; they are exempt from the `Action<Options>` migration in `conventions.md` until the user plans that change.

## Cryptography

- `CryptographyOptions` and `DsCryptographyService`.
- Since 8.4.0, `DsCryptographyService` receives only `IOptions<CryptographyOptions>` (no `IConfiguration`), and `CryptographyOptions` has no default `Key` or `InitializationVector`: the host application must load both, and the constructor throws if they are missing or invalid. Data encrypted before 8.4.0 used the defaults from version 8.3.2. Do not reintroduce default values, a fallback, or an `IConfiguration` dependency without an explicit request.
