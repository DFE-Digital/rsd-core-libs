# Dependencies

Internal: Security → Caching; Notifications → Contracts (older pin possible). Tests → Testing project.

FlexForms consumption (pins drift; exact versions per consumer on 2026-11-17 are in [`ecosystem.md`](ecosystem.md) section 8. Since the contributor-invite merge every FlexForms consumer except Prism is on the .NET 10 majors (Contracts 2.x, Security 2.x, Caching 2.x, Messaging 1.x)):

| Package | api | web | prism | latest (nuget.org) |
|---------|-----|-----|-------|--------------------|
| Contracts | yes | yes | yes | 2.0.10 for the Ledger maintenance DTOs (FlexForms api/web pin 2.0.10 once published; 2.0.9 before) |
| Security | yes | yes | no | 2.0.2 |
| Caching | yes | yes | no | 2.0.0 |
| Http | yes | yes | no | 2.0.0 |
| Email, FileStorage, Notifications | api | — | — | 1.0.0 |
| AsyncProcessing, Utilities | api | — | — | 2.0.0 |
| Messaging.Contracts | yes | yes | yes | 1.0.0 |
| Messaging.MassTransit | yes | yes | no | 1.0.0 |
| Testing | tests | tests | — | 2.0.0 |

ClamAV API uses AsyncProcessing + Security. File-scanner uses Messaging.* + Caching + ClamAV.Api.Client.

## Contracts 2.x

Contracts 2.0.0 onwards targets **net10.0 only**. A consumer that still multi-targets net8.0 (historically `GovUK.Dfe.FlexForms.Api.Client`) must drop net8.0 before moving to 2.x.

Test Authentication authenticator app DTOs (`VerifyTestAuthAuthenticatorCodeRequest`, `ConfirmTestAuthAuthenticatorSetupRequest`, `BeginTestAuthAuthenticatorSetupResponse`, `TestAuthAuthenticatorStatusResponse`) were added in 2.0.1. Login verification reuses `VerifyTestAuthPasswordResponse`. Administrator-issued setup codes (`CreateTestAuthAuthenticatorInviteRequest`, `CreateTestAuthAuthenticatorInviteResponse`, `RedeemTestAuthAuthenticatorInviteRequest`) were added in 2.0.2; redeeming reuses `BeginTestAuthAuthenticatorSetupResponse`, and confirming reuses `VerifyTestAuthAuthenticatorCodeRequest` / `VerifyTestAuthPasswordResponse`. Consumers that must bump to the release containing them: flexforms-api (Domain + Api.Client, then republish the client), then flexforms-web.

`AddContributorRequest.Permissions` (`ContributorInvitePermissions`) was added after 2.0.2. When set, the API grants direct Application / ApplicationFiles access from those flags (Application Read always). When null, legacy template `contributorRoleId` behaviour applies. Consumers that must bump: flexforms-api (Domain + Api.Client), then flexforms-web.

Ledger platform dashboard DTOs (`PlatformLedgerDtos.cs`: `LedgerOverviewDto`, `LedgerTenantsDto`, `LedgerTenantSummaryDto`, `LedgerTenantDetailDto`, `LedgerPlatformHealthDto` and their parts) were added for 2.0.8. They are additive and read-only. Consumers that must bump: flexforms-api (Domain + Api.Client, then republish the client), then flexforms-web. Prism does not read them.

Ledger "Platform health" and per-tenant reporting export DTOs (`PlatformLedgerMonitoringDtos.cs`: `LedgerMessagingDto`, `LedgerServicesDto`, `LedgerConfigChangesDto`, `LedgerExceptionsDto`, `LedgerTenantExportDto` and their parts) were added for 2.0.9. Additive and read-only. Same bump order: flexforms-api (Domain + Api.Client, republish the client), then flexforms-web. Prism does not read them.

Ledger maintenance DTOs (`PlatformLedgerMaintenanceDtos.cs`: dead letters, Prism freshness, scanning, expiries, sign-ins, per-tenant errors) and optional new members on existing ones (`LedgerSubscriptionDto.Abandoned`, `LedgerTopicDto.MaxSizeInBytes`, `LedgerDatabaseHealthDto.LastMigration`/`PendingMigrations`, `LedgerPlatformHealthDto.ContractsVersion`), and `LedgerMonitoringTargetsDto` (with `LedgerTelemetryResourceDto`, `LedgerServiceRoleDto`: resource ids and role names for the Ledger's optional browser-side Azure sign-in; never keys or URLs), are for 2.0.10. All additive with defaults, so a 2.0.9 consumer keeps working. Bump order: flexforms-api (Domain + Api.Client 0.0.65, republish the client), then flexforms-web. Prism does not read them.

`UserAuthorizationDto.InviteScopedApplicationKeys` carries contributor-invite scope markers through GetMyPermissions / claim reconstruction (Web and Entra app-only providers). Any client that rebuilds claims from this DTO must re-emit each key as a `ContributorInvite:{id}:Scope` permission claim. Consumers that must bump: flexforms-api (Domain + Api.Client), then flexforms-web.

Test Authentication sign-in lockouts (next release after 2.0.5; FlexForms pins it as **2.0.6**): `VerifyTestAuthPasswordResponse` gains `IsLockedOut`, `IsPermanentLockout` and `RetryAfterSeconds` (optional positional parameters with defaults, so `new VerifyTestAuthPasswordResponse(true)` still compiles, but the constructor signature changed: consumers must recompile, not just swap the DLL). New `TestAuthSignInLockStatusResponse` and `SetTestAuthSignInLockRequest` back the API's administrator lock endpoints. Consumers that must bump: flexforms-api (Domain + Api.Client, then republish the client), then flexforms-web.
