namespace GovUK.Dfe.CoreLibs.Contracts.ExternalApplications.Models.Response;

// Read-only shapes for the maintenance sections of the FlexForms Ledger's "Platform health" tab
// (SuperAdmin only): dead letters, reporting freshness, file scanning, expiry dates, sign-ins and
// errors per tenant. Every endpoint that returns these is a GET and changes nothing. Each source
// reports its own LedgerSourceStateDto, so one source that is not set up never fails the response.

/// <summary>
/// One dead-lettered message, read with a peek (it stays on the queue).
/// </summary>
/// <param name="SequenceNumber">Service Bus' number for the message within the subscription.</param>
/// <param name="Reason">Why Service Bus or the consumer dead-lettered it (<c>DeadLetterReason</c>).</param>
/// <param name="ErrorDescription">The consumer's description of the failure, shortened.</param>
/// <param name="MessageType">The message type, from the MassTransit envelope or the <c>Subject</c>, when known.</param>
/// <param name="TenantId">The tenant the message was for, from its routing headers, when present.</param>
/// <param name="Properties">The message's application properties, shortened. Values of properties whose names suggest a secret are replaced.</param>
/// <param name="BodyPreview">The start of the body with e-mail addresses, tokens and signed URLs replaced. Never the whole body.</param>
/// <param name="BodyBytes">The body's full size.</param>
public sealed record LedgerDeadLetterDto(
    long SequenceNumber,
    string? MessageId,
    DateTimeOffset EnqueuedUtc,
    int DeliveryCount,
    string? Reason,
    string? ErrorDescription,
    string? DeadLetterSource,
    string? MessageType,
    Guid? TenantId,
    string? TenantName,
    IReadOnlyDictionary<string, string> Properties,
    string? BodyPreview,
    long BodyBytes);

/// <summary>
/// The oldest dead-lettered messages on one subscription.
/// </summary>
/// <param name="State">State of the read. Peeking needs the Listen right, or Azure Service Bus Data Receiver for an identity.</param>
/// <param name="DeadLetterMessages">How many messages the dead-letter queue holds in total.</param>
/// <param name="Messages">The oldest messages, oldest first, at most the number asked for.</param>
public sealed record LedgerDeadLettersDto(
    DateTimeOffset GeneratedAtUtc,
    string Topic,
    string Subscription,
    LedgerSourceStateDto State,
    long DeadLetterMessages,
    IReadOnlyList<LedgerDeadLetterDto> Messages);

/// <summary>
/// How far reporting (Prism) is behind FlexForms for one tenant.
/// </summary>
/// <param name="Applications">Applications FlexForms holds for the tenant, or null when its database could not be read.</param>
/// <param name="ProjectedApplications">Applications reporting holds (deleted ones excluded), or null when reporting could not be read.</param>
/// <param name="LastChangeUtc">The latest application change in FlexForms.</param>
/// <param name="LastProjectedChangeUtc">The latest application change reporting has projected.</param>
/// <param name="LagMinutes">Minutes between the two, when both are known and FlexForms is ahead.</param>
/// <param name="OutdatedProjections">Applications projected by an older projector or view contract than reporting now runs. A reprojection fixes them.</param>
/// <param name="Excluded">True when reporting is set to skip the tenant (test tenants).</param>
/// <param name="Status"><c>Pass</c>, <c>Warn</c> or <c>Fail</c>.</param>
public sealed record LedgerPrismTenantDto(
    Guid TenantId,
    string TenantName,
    int? Applications,
    int? ProjectedApplications,
    DateTimeOffset? LastChangeUtc,
    DateTimeOffset? LastProjectedChangeUtc,
    int? LagMinutes,
    int OutdatedProjections,
    bool Excluded,
    string Status);

/// <summary>
/// A reporting backfill or reconciliation run.
/// </summary>
/// <param name="Kind"><c>Backfill</c> or <c>Reconciliation</c>.</param>
/// <param name="Status">For example <c>Queued</c>, <c>Running</c>, <c>Completed</c>, <c>Failed</c> or <c>Cancelled</c>.</param>
public sealed record LedgerPrismOperationDto(
    Guid OperationId,
    string Kind,
    Guid? TenantId,
    string? TenantName,
    string Status,
    int ApplicationsScanned,
    int MessagesEnqueued,
    DateTimeOffset CreatedUtc,
    DateTimeOffset? CompletedUtc,
    string? Error);

/// <summary>
/// Reporting (Prism) freshness: per tenant, how far it is behind FlexForms, plus its runs.
/// </summary>
/// <param name="State">State of the read from reporting.</param>
/// <param name="ProjectorVersion">The projector version reporting runs now.</param>
/// <param name="ContractVersion">The view contract version reporting runs now.</param>
/// <param name="Operations">Runs still going, then the latest finished ones, newest first.</param>
public sealed record LedgerPrismDto(
    DateTimeOffset GeneratedAtUtc,
    LedgerSourceStateDto State,
    int? ProjectorVersion,
    int? ContractVersion,
    IReadOnlyList<LedgerPrismTenantDto> Tenants,
    IReadOnlyList<LedgerPrismOperationDto> Operations);

/// <summary>
/// One infected upload. The file name is left out: it can carry personal data.
/// </summary>
public sealed record LedgerInfectedFileDto(
    DateTimeOffset TimestampUtc,
    Guid? TenantId,
    string? TenantName,
    string? MalwareName);

/// <summary>
/// The virus definitions the scanning engine is using.
/// </summary>
/// <param name="EngineVersion">For example <c>1.4.1</c>.</param>
/// <param name="SignatureVersion">The definitions database version, for example <c>27500</c>.</param>
/// <param name="SignatureDateUtc">When those definitions were published.</param>
/// <param name="Status"><c>Pass</c>, <c>Warn</c> (older than a day) or <c>Fail</c> (older than three days).</param>
public sealed record LedgerVirusDefinitionsDto(
    string? EngineVersion,
    string? SignatureVersion,
    DateTimeOffset? SignatureDateUtc,
    string Status);

/// <summary>
/// The file scanning pipeline over the last 24 hours.
/// </summary>
/// <param name="Telemetry">State of the Application Insights read that counts scan results.</param>
/// <param name="Engine">State of the ClamAV health read that gives the definitions.</param>
/// <param name="Clean">Distinct files reported clean.</param>
/// <param name="Infected">Distinct files reported infected (and deleted).</param>
/// <param name="Errors">Distinct files the scanner could not give a result for.</param>
/// <param name="RequestsWaiting">Scan requests waiting on Service Bus, when it could be read.</param>
/// <param name="Definitions">The scanning engine's definitions, when its health endpoint reports them.</param>
/// <param name="RecentInfected">The latest infected uploads, newest first.</param>
public sealed record LedgerScanningDto(
    DateTimeOffset GeneratedAtUtc,
    LedgerSourceStateDto Telemetry,
    LedgerSourceStateDto Engine,
    long? Clean,
    long? Infected,
    long? Errors,
    long? RequestsWaiting,
    LedgerVirusDefinitionsDto? Definitions,
    IReadOnlyList<LedgerInfectedFileDto> RecentInfected);

/// <summary>
/// Something that stops working on a known date.
/// </summary>
/// <param name="Kind"><c>Certificate</c>, <c>ClientSecret</c> or <c>DataProtectionKey</c>.</param>
/// <param name="Name">What it belongs to, for example a hostname or an app registration's name.</param>
/// <param name="Detail">Extra context, for example the certificate's issuer. Never the secret itself.</param>
/// <param name="ExpiresUtc">When it expires, or null when it could not be read.</param>
/// <param name="DaysLeft">Whole days until then; negative once expired.</param>
/// <param name="Status"><c>Pass</c>, <c>Warn</c> (within 30 days) or <c>Fail</c> (within 7 days, expired, or unreadable).</param>
public sealed record LedgerExpiryDto(
    string Kind,
    string Name,
    string? Detail,
    DateTimeOffset? ExpiresUtc,
    int? DaysLeft,
    string Status);

/// <summary>
/// Expiry dates across the platform, soonest first.
/// </summary>
/// <param name="Sources">State of each read: TLS certificates, Entra app registrations (needs Microsoft Graph Application.Read.All), the API's Data Protection keys.</param>
public sealed record LedgerExpiriesDto(
    DateTimeOffset GeneratedAtUtc,
    IReadOnlyList<LedgerSourceStateDto> Sources,
    IReadOnlyList<LedgerExpiryDto> Items);

/// <summary>
/// Sign-in activity for one tenant over the last 24 hours.
/// </summary>
/// <param name="Exchanges">Token exchanges (each sign-in to the site exchanges one).</param>
/// <param name="Refused">Exchanges the API refused with 401 or 403, for example a user who is not a member.</param>
/// <param name="Failed">Exchanges that failed with a server error.</param>
/// <param name="LockedAccounts">Test Auth accounts locked now.</param>
public sealed record LedgerSignInTenantDto(
    Guid TenantId,
    string TenantName,
    long? Exchanges,
    long? Refused,
    long? Failed,
    int LockedAccounts,
    string Status);

/// <summary>
/// A Test Auth account locked after too many attempts. The e-mail address is masked.
/// </summary>
public sealed record LedgerSignInLockDto(
    Guid TenantId,
    string TenantName,
    string MaskedEmail,
    DateTimeOffset LockedUtc,
    string? LockedBy);

/// <summary>
/// Sign-in health across tenants over the last 24 hours.
/// </summary>
/// <param name="Telemetry">State of the Application Insights read. Per-tenant counts need the API's tenant tag on request telemetry.</param>
/// <param name="Locks">State of the Test Auth lock read.</param>
public sealed record LedgerSignInsDto(
    DateTimeOffset GeneratedAtUtc,
    LedgerSourceStateDto Telemetry,
    LedgerSourceStateDto Locks,
    IReadOnlyList<LedgerSignInTenantDto> Tenants,
    IReadOnlyList<LedgerSignInLockDto> RecentLocks);

/// <summary>
/// API requests and errors for one tenant over the range.
/// </summary>
/// <param name="FailureRate">Failed requests as a fraction of all requests (0 to 1).</param>
/// <param name="P95Ms">95th percentile request duration in milliseconds.</param>
/// <param name="NotifyFailures">Failed calls to GOV.UK Notify.</param>
public sealed record LedgerTenantErrorsRowDto(
    Guid TenantId,
    string TenantName,
    long Requests,
    long FailedRequests,
    double FailureRate,
    double? P95Ms,
    long Exceptions,
    long NotifyFailures,
    string Status);

/// <summary>
/// One of the slowest API operations over the range.
/// </summary>
public sealed record LedgerSlowOperationDto(
    string Operation,
    long Requests,
    long FailedRequests,
    double P95Ms);

/// <summary>
/// Requests, errors and GOV.UK Notify failures per tenant, and the slowest operations.
/// </summary>
/// <param name="Range"><c>1h</c>, <c>24h</c> or <c>7d</c>.</param>
/// <param name="Sources">State of each Application Insights read.</param>
/// <param name="UntaggedRequests">Requests with no tenant tag (sign-in, health checks, internal calls).</param>
public sealed record LedgerTenantErrorsDto(
    DateTimeOffset GeneratedAtUtc,
    string Range,
    IReadOnlyList<LedgerSourceStateDto> Sources,
    IReadOnlyList<LedgerTenantErrorsRowDto> Tenants,
    IReadOnlyList<LedgerSlowOperationDto> SlowOperations,
    long UntaggedRequests);

/// <summary>
/// One Application Insights resource the Ledger reads, so a signed-in SuperAdmin's browser can read it
/// with their own Azure account. Resource ids are not secrets; never put keys or connection strings here.
/// </summary>
/// <param name="Name">Display name, for example <c>flexforms-api</c>.</param>
/// <param name="ResourceId">ARM id of the Application Insights component.</param>
public sealed record LedgerTelemetryResourceDto(string Name, string ResourceId);

/// <summary>
/// A service on the Services panel and the Application Insights role whose last hour it shows.
/// </summary>
public sealed record LedgerServiceRoleDto(string Key, string Name, string? RoleName);

/// <summary>
/// What the Ledger's Azure reads point at. The page uses it to run the same reads as the signed-in
/// SuperAdmin instead of as the API's identity.
/// </summary>
/// <param name="ApplicationInsights">Resources in configured order. The first is the API's own.</param>
/// <param name="ServiceBusResourceId">ARM id of the Service Bus namespace for Azure Monitor metrics, when set.</param>
/// <param name="Services">Each service's Application Insights role, when set.</param>
/// <param name="Topics">The Service Bus topics the Ledger watches.</param>
/// <param name="PortalBaseUrl">Azure Portal base address for links.</param>
public sealed record LedgerMonitoringTargetsDto(
    IReadOnlyList<LedgerTelemetryResourceDto> ApplicationInsights,
    string? ServiceBusResourceId,
    IReadOnlyList<LedgerServiceRoleDto> Services,
    IReadOnlyList<string> Topics,
    string PortalBaseUrl);
