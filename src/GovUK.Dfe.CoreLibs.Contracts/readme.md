# GovUK.Dfe.CoreLibs.Contracts

Shared request/response DTOs and enums for FlexForms (`ExternalApplications` namespaces).

## Notable shapes

- `AddContributorRequest.Permissions` (`ContributorInvitePermissions`) — invite-time Application / ApplicationFiles grants.
- `UserAuthorizationDto.InviteScopedApplicationKeys` (2.0.4+) — application resource keys that must be re-emitted as `ContributorInvite:{key}:Scope` permission claims when clients rebuild claims from GetMyPermissions, so the invite's checkboxes stay the effective file access for that application.
- `VerifyTestAuthPasswordResponse.IsLockedOut` / `IsPermanentLockout` / `RetryAfterSeconds` (2.0.6+) — why a Test Authentication sign-in was refused: a temporary lockout after too many wrong authenticator codes (with the seconds left), or an administrator lock that never expires.
- `TestAuthSignInLockStatusResponse` and `SetTestAuthSignInLockRequest` (2.0.6+) — administrator view and control of a user's Test Authentication sign-in lock.
- `PlatformLedgerDtos.cs` (2.0.8+) — read-only shapes for the SuperAdmin "Ledger" platform dashboard: `LedgerOverviewDto` (totals and a created/submitted time series), `LedgerTenantsDto` / `LedgerTenantSummaryDto` (one row per tenant with issues), `LedgerTenantDetailDto` (members by role, applications by status, files by scan status, templates, checks) and `LedgerPlatformHealthDto` (catalogue refresh and per-database reachability; never server names or connection strings). Additive only: Prism does not need a bump.
- `PlatformLedgerMonitoringDtos.cs` (2.0.9+) — the Ledger's "Platform health" tab and per-tenant reporting export: `LedgerMessagingDto` (Service Bus topics, subscription queue depths, hourly published/delivered counts), `LedgerServicesDto` (health checks and Application Insights activity per linked service), `LedgerConfigChangesDto` (tenant setting changes from the settings audit, never values), `LedgerExceptionsDto` (exceptions across Application Insights resources, with portal links) and `LedgerTenantExportDto` (a tenant's reporting export default and per-template field counts). Each source carries a `LedgerSourceStateDto` so one missing source does not fail the response. Additive only.
