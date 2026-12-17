namespace GovUK.Dfe.CoreLibs.Contracts.ExternalApplications.Models.Response;

// Read-only shapes for the FlexForms "Ledger" platform dashboard (SuperAdmin only).
// Every endpoint that returns these is a GET and changes nothing. Counts are best-effort
// snapshots: a tenant whose database could not be read is reported with DataAvailable = false
// rather than failing the whole response.

/// <summary>
/// A labelled count, used for breakdowns (members by role, applications by status, files by scan status).
/// </summary>
public sealed record LedgerCountDto(string Label, int Count);

/// <summary>
/// One problem the Ledger wants a SuperAdmin to look at.
/// </summary>
/// <param name="Severity"><c>Fail</c> or <c>Warn</c>.</param>
/// <param name="Code">Stable machine code, for example <c>no-tenant-admin</c>.</param>
/// <param name="Title">Short sentence for the UI.</param>
/// <param name="Detail">Why it matters and where to fix it.</param>
public sealed record LedgerIssueDto(string Severity, string Code, string Title, string Detail);

/// <summary>
/// Applications created and submitted in one time bucket (an hour for the 24h range, a day otherwise).
/// </summary>
public sealed record LedgerTimePointDto(DateTimeOffset BucketStartUtc, int Created, int Submitted);

/// <summary>
/// Platform-wide totals and activity for a time range.
/// </summary>
/// <param name="Range"><c>24h</c>, <c>7d</c> or <c>30d</c>.</param>
/// <param name="ApplicationsCreated">Applications created in the range.</param>
/// <param name="ApplicationsSubmitted">Applications whose submission falls in the range.</param>
/// <param name="PreviousApplicationsCreated">The same count for the equal-length window before the range.</param>
/// <param name="PreviousApplicationsSubmitted">The same count for the equal-length window before the range.</param>
/// <param name="UnavailableTenants">Names of tenants whose database could not be read; their numbers are missing from the totals.</param>
public sealed record LedgerOverviewDto(
    string Range,
    DateTimeOffset GeneratedAtUtc,
    int TenantCount,
    int ActiveMemberCount,
    int TenantAdminCount,
    int TemplateCount,
    int LiveTemplateCount,
    int ApplicationsCreated,
    int ApplicationsSubmitted,
    int PreviousApplicationsCreated,
    int PreviousApplicationsSubmitted,
    IReadOnlyList<LedgerTimePointDto> Series,
    IReadOnlyList<string> UnavailableTenants);

/// <summary>
/// One tenant's row on the Ledger.
/// </summary>
/// <param name="HasIsolatedDatabase">True when no other tenant shares this tenant's EA database.</param>
/// <param name="DataAvailable">False when the tenant's database could not be read; counts are then zero.</param>
/// <param name="ActiveMemberCount">Active tenant memberships.</param>
/// <param name="TenantAdminCount">Active memberships whose role is the tenant Admin role.</param>
/// <param name="DailyApplicationsLast14Days">Applications created per UTC day, oldest first, 14 values.</param>
/// <param name="Status"><c>Pass</c>, <c>Warn</c> or <c>Fail</c>: the worst of <paramref name="Issues"/>.</param>
public sealed record LedgerTenantSummaryDto(
    Guid TenantId,
    string TenantName,
    IReadOnlyList<string> Hostnames,
    string? InteractiveAuthScheme,
    bool HasIsolatedDatabase,
    bool DataAvailable,
    int ActiveMemberCount,
    int TenantAdminCount,
    int TemplateCount,
    int LiveTemplateCount,
    int ApplicationsLast30Days,
    DateTimeOffset? LastActivityUtc,
    IReadOnlyList<int> DailyApplicationsLast14Days,
    string Status,
    IReadOnlyList<LedgerIssueDto> Issues);

/// <summary>
/// Every tenant in the platform catalogue.
/// </summary>
public sealed record LedgerTenantsDto(
    DateTimeOffset GeneratedAtUtc,
    IReadOnlyList<LedgerTenantSummaryDto> Tenants);

/// <summary>
/// One template owned by a tenant.
/// </summary>
/// <param name="OpenApplications">Applications on any version of this template that are neither submitted nor deleted.</param>
public sealed record LedgerTemplateDto(
    Guid TemplateId,
    string Name,
    bool IsLive,
    int VersionCount,
    string? LatestVersion,
    int OpenApplications);

/// <summary>
/// The Ledger's detail panel for one tenant.
/// </summary>
/// <param name="FilesPendingScanOverThirtyMinutes">Files still waiting for a scan or validation result after 30 minutes.</param>
/// <param name="Checks">Configuration checks, same shape as Tenant Settings health.</param>
public sealed record LedgerTenantDetailDto(
    Guid TenantId,
    string TenantName,
    DateTimeOffset GeneratedAtUtc,
    IReadOnlyList<string> Hostnames,
    IReadOnlyList<string> FrontendOrigins,
    string? InteractiveAuthScheme,
    bool HasIsolatedDatabase,
    bool DataAvailable,
    IReadOnlyList<LedgerCountDto> MembersByRole,
    int InactiveMemberCount,
    IReadOnlyList<LedgerCountDto> ApplicationsByStatus,
    IReadOnlyList<LedgerCountDto> FilesByValidationStatus,
    int FilesPendingScanOverThirtyMinutes,
    long FileStorageBytes,
    IReadOnlyList<LedgerTemplateDto> Templates,
    IReadOnlyList<TenantHealthCheckDto> Checks,
    IReadOnlyList<LedgerIssueDto> Issues);

/// <summary>
/// Reachability of one EA database. Never carries a server name or connection string.
/// </summary>
/// <param name="Label">Display label, for example <c>Database 2</c>.</param>
/// <param name="TenantNames">Tenants stored in this database.</param>
/// <param name="PendingOutboxMessages">Messages waiting in the transactional outbox, or null when unknown.</param>
/// <param name="Error">Short, non-sensitive reason when <paramref name="Reachable"/> is false.</param>
/// <param name="LastMigration">The newest EF migration applied to this database, or null when it could not be read.</param>
/// <param name="PendingMigrations">Migrations the API has that this database has not applied. Above zero means the database is behind.</param>
public sealed record LedgerDatabaseHealthDto(
    string Label,
    IReadOnlyList<string> TenantNames,
    bool Reachable,
    int? LatencyMs,
    int? PendingOutboxMessages,
    DateTimeOffset? OldestOutboxMessageUtc,
    string? Error,
    string? LastMigration = null,
    int? PendingMigrations = null);

/// <summary>
/// Platform health strip: configuration catalogue state and each EA database.
/// </summary>
/// <param name="ContractsVersion">The version of GovUK.Dfe.CoreLibs.Contracts the API was built with, so the Ledger can compare it with Web's.</param>
public sealed record LedgerPlatformHealthDto(
    DateTimeOffset GeneratedAtUtc,
    string Environment,
    string? ApiVersion,
    string ConfigSource,
    DateTimeOffset? LastCatalogueRefreshUtc,
    int TenantCount,
    IReadOnlyList<LedgerDatabaseHealthDto> Databases,
    string? ContractsVersion = null);
