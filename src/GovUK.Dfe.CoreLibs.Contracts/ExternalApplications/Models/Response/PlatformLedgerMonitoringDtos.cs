namespace GovUK.Dfe.CoreLibs.Contracts.ExternalApplications.Models.Response;

// Read-only shapes for the "Platform health" tab of the FlexForms Ledger (SuperAdmin only):
// Service Bus topics, linked services, tenant configuration changes and recent exceptions.
// Every endpoint that returns these is a GET and changes nothing. Each source reports its own
// state, so one source that is not set up (or not reachable) never fails the whole response.

/// <summary>
/// The state of one monitoring source, such as Service Bus queue depths or an Application Insights resource.
/// </summary>
/// <param name="Name">What the source is, for example <c>Service Bus</c> or the Application Insights resource's name.</param>
/// <param name="State"><c>Ok</c>, <c>NotConfigured</c>, <c>Forbidden</c> (the API's identity lacks a role) or <c>Unavailable</c>.</param>
/// <param name="Detail">Why, in words a SuperAdmin can act on. Never a secret or a connection string.</param>
public sealed record LedgerSourceStateDto(string Name, string State, string? Detail);

/// <summary>
/// One time bucket of a numeric series.
/// </summary>
public sealed record LedgerMetricPointDto(DateTimeOffset BucketStartUtc, long Value);

/// <summary>
/// One subscription on a Service Bus topic, with its current message counts.
/// </summary>
/// <param name="ActiveMessages">Messages waiting to be processed.</param>
/// <param name="DeadLetterMessages">Messages that failed and were moved to the dead-letter queue.</param>
/// <param name="Status"><c>Pass</c>, <c>Warn</c> or <c>Fail</c>.</param>
/// <param name="Abandoned">True when nothing has read the subscription for longer than the configured number of days.
/// Its backlog is then reported as a warning, not a failure: it needs deleting, not scaling.</param>
public sealed record LedgerSubscriptionDto(
    string Name,
    long ActiveMessages,
    long DeadLetterMessages,
    long TransferDeadLetterMessages,
    long TotalMessages,
    DateTimeOffset? LastAccessedUtc,
    string Status,
    bool Abandoned = false);

/// <summary>
/// One Service Bus topic used by FlexForms.
/// </summary>
/// <param name="Purpose">What the topic carries and who reads it.</param>
/// <param name="Exists">False when the topic is not in the namespace.</param>
/// <param name="Published1h">Messages sent to the topic in the last hour (Azure Monitor <c>IncomingMessages</c>), or null without metrics.</param>
/// <param name="Delivered24h">Messages handed to consumers in the last 24 hours (Azure Monitor <c>OutgoingMessages</c>), or null without metrics.</param>
/// <param name="PublishedSeries">Messages sent per hour for the last 24 hours, oldest first. Empty without metrics.</param>
/// <param name="DeliveredSeries">Messages delivered per hour for the last 24 hours, oldest first. Empty without metrics.</param>
/// <param name="Status"><c>Pass</c>, <c>Warn</c> or <c>Fail</c>: the worst of the topic and its subscriptions.</param>
/// <param name="MaxSizeInBytes">The topic's size limit. When a topic is full, Service Bus refuses new messages.</param>
public sealed record LedgerTopicDto(
    string Name,
    string? Purpose,
    bool Exists,
    long ScheduledMessages,
    long SizeInBytes,
    DateTimeOffset? LastAccessedUtc,
    long? Published1h,
    long? Published24h,
    long? Delivered1h,
    long? Delivered24h,
    IReadOnlyList<LedgerMetricPointDto> PublishedSeries,
    IReadOnlyList<LedgerMetricPointDto> DeliveredSeries,
    IReadOnlyList<LedgerSubscriptionDto> Subscriptions,
    string Status,
    long? MaxSizeInBytes = null);

/// <summary>
/// Service Bus topics, their subscriptions' queue depths and, when Azure Monitor is set up, message throughput.
/// </summary>
/// <param name="Namespace">The namespace host name, for example <c>flexforms-dev.servicebus.windows.net</c>.</param>
/// <param name="Queues">State of the queue-depth read (Service Bus administration).</param>
/// <param name="Metrics">State of the throughput read (Azure Monitor metrics).</param>
public sealed record LedgerMessagingDto(
    DateTimeOffset GeneratedAtUtc,
    string? Namespace,
    LedgerSourceStateDto Queues,
    LedgerSourceStateDto Metrics,
    IReadOnlyList<LedgerTopicDto> Topics);

/// <summary>
/// Requests and exceptions a service reported to Application Insights in the last hour.
/// </summary>
public sealed record LedgerServiceTelemetryDto(
    long Requests,
    long FailedRequests,
    long Exceptions,
    DateTimeOffset? LastSeenUtc);

/// <summary>
/// One service the platform depends on (API, Web, Prism, file scanner, ClamAV, Redis, Service Bus…).
/// </summary>
/// <param name="Key">Stable identifier, for example <c>prism</c>.</param>
/// <param name="Status"><c>Pass</c>, <c>Warn</c>, <c>Fail</c> or <c>Unknown</c> (nothing to check it with).</param>
/// <param name="Detail">What was checked and what happened, for example <c>HTTP 503</c>.</param>
/// <param name="LatencyMs">Round trip of the health check, when one ran.</param>
/// <param name="Version">Version the service reported, when it reports one.</param>
/// <param name="Telemetry">Last hour from Application Insights, when the service's role name is set up.</param>
public sealed record LedgerServiceDto(
    string Key,
    string Name,
    string? Description,
    string Status,
    string? Detail,
    int? LatencyMs,
    int? HttpStatusCode,
    string? Version,
    DateTimeOffset CheckedAtUtc,
    LedgerServiceTelemetryDto? Telemetry);

/// <summary>
/// Health of every service the platform links to.
/// </summary>
/// <param name="Telemetry">State of the Application Insights read that fills each service's <c>Telemetry</c>.</param>
public sealed record LedgerServicesDto(
    DateTimeOffset GeneratedAtUtc,
    IReadOnlyList<LedgerServiceDto> Services,
    LedgerSourceStateDto Telemetry);

/// <summary>
/// One change to a tenant's settings, from the TenantConfig settings audit.
/// </summary>
/// <param name="Action">For example <c>Created</c>, <c>Updated</c> or <c>Revealed</c>.</param>
/// <param name="ActorEmail">Who made the change.</param>
/// <param name="WasSecret">True when the setting holds a secret. The value itself is never returned.</param>
/// <param name="Details">Non-secret context the audit recorded, if any.</param>
public sealed record LedgerConfigChangeDto(
    Guid Id,
    Guid TenantId,
    string TenantName,
    string Category,
    string Target,
    string Action,
    string ActorEmail,
    DateTimeOffset ChangedAtUtc,
    bool WasSecret,
    string? Details);

/// <summary>
/// Recent tenant setting changes, newest first.
/// </summary>
/// <param name="HasMore">True when more changes match than were returned.</param>
public sealed record LedgerConfigChangesDto(
    DateTimeOffset GeneratedAtUtc,
    IReadOnlyList<LedgerConfigChangeDto> Changes,
    bool HasMore);

/// <summary>
/// One exception recorded in Application Insights.
/// </summary>
/// <param name="Source">The Application Insights resource it came from (its configured name).</param>
/// <param name="Role">The reporting service (<c>cloud_RoleName</c>).</param>
/// <param name="ProblemId">Application Insights' grouping key for the same failure.</param>
/// <param name="Message">The outermost message, shortened. Telemetry is masked for personal data when it is written.</param>
/// <param name="Operation">The request or function that failed (<c>operation_Name</c>).</param>
/// <param name="TenantId">The tenant on the request, when the telemetry recorded one.</param>
/// <param name="DetailsUrl">Azure portal link to the end-to-end transaction.</param>
public sealed record LedgerExceptionDto(
    DateTimeOffset TimestampUtc,
    string Source,
    string? Role,
    string? ProblemId,
    string? Type,
    string? Message,
    string? Operation,
    string? OperationId,
    Guid? TenantId,
    string? TenantName,
    string? DetailsUrl);

/// <summary>
/// Exceptions that share a problem id, with how often they happened in the range.
/// </summary>
/// <param name="DetailsUrl">Azure portal link to a Logs query for this problem in the range.</param>
public sealed record LedgerExceptionGroupDto(
    string Source,
    string? ProblemId,
    string? Type,
    string? Message,
    long Count,
    IReadOnlyList<string> Roles,
    IReadOnlyList<string> TenantNames,
    DateTimeOffset LastSeenUtc,
    string? DetailsUrl);

/// <summary>
/// Exceptions across every configured Application Insights resource.
/// </summary>
/// <param name="Range"><c>1h</c>, <c>24h</c> or <c>7d</c>.</param>
/// <param name="Total">Exceptions in the range across every source that answered.</param>
/// <param name="Series">Exceptions per bucket (5 minutes for 1h, an hour for 24h, a day for 7d), oldest first.</param>
/// <param name="Groups">The most frequent problems, most frequent first.</param>
/// <param name="Recent">The latest exceptions, newest first.</param>
public sealed record LedgerExceptionsDto(
    DateTimeOffset GeneratedAtUtc,
    string Range,
    DateTimeOffset FromUtc,
    DateTimeOffset ToUtc,
    IReadOnlyList<LedgerSourceStateDto> Sources,
    long Total,
    IReadOnlyList<LedgerMetricPointDto> Series,
    IReadOnlyList<LedgerExceptionGroupDto> Groups,
    IReadOnlyList<LedgerExceptionDto> Recent);

/// <summary>
/// One template's reporting (Prism) export settings, summarised for the Ledger.
/// </summary>
/// <param name="InReporting">False when reporting does not know the template yet (nothing projected).</param>
/// <param name="DefaultMode">What happens to undecided fields once inheritance is resolved: <c>ApproveFirst</c> or <c>ExportAll</c>.</param>
/// <param name="DefaultSource">Where that default comes from: <c>BuiltIn</c>, <c>Tenant</c> or <c>Template</c>.</param>
/// <param name="AllowedFields">Fields a template author allowed.</param>
/// <param name="AllowedByDefaultFields">Undecided fields exported because the default is <c>ExportAll</c>.</param>
/// <param name="DeniedFields">Fields a template author denied.</param>
/// <param name="UnclassifiedFields">Undecided fields not exported because the default is <c>ApproveFirst</c>.</param>
/// <param name="LastDecidedBy">Who made the latest field decision, if any.</param>
public sealed record LedgerExportTemplateDto(
    Guid TemplateId,
    string Name,
    bool InReporting,
    int? PolicyVersion,
    string? DefaultMode,
    string? DefaultSource,
    int AllowedFields,
    int AllowedByDefaultFields,
    int DeniedFields,
    int UnclassifiedFields,
    string? LastDecidedBy,
    DateTime? LastDecidedAt,
    string? Error);

/// <summary>
/// A tenant's reporting (Prism) export settings: the tenant default and each template's field decisions.
/// Read from reporting; the same settings tenant admins manage on their admin page.
/// </summary>
/// <param name="State">State of the read from reporting (<c>Ok</c>, <c>NotConfigured</c>, <c>Unavailable</c>).</param>
/// <param name="TenantDefaultMode">The tenant's default for undecided fields once resolved, or null when it could not be read.</param>
/// <param name="TenantDefaultSet">What the tenant set: <c>Inherit</c>, <c>ApproveFirst</c> or <c>ExportAll</c>.</param>
public sealed record LedgerTenantExportDto(
    Guid TenantId,
    DateTimeOffset GeneratedAtUtc,
    LedgerSourceStateDto State,
    string? TenantDefaultMode,
    string? TenantDefaultSet,
    string? TenantDefaultDecidedBy,
    DateTime? TenantDefaultDecidedAt,
    IReadOnlyList<LedgerExportTemplateDto> Templates);
