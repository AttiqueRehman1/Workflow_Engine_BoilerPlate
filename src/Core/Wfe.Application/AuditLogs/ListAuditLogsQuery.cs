namespace Wfe.Application.AuditLogs;

/// <summary>List the current tenant's audit log, newest first.</summary>
public sealed record ListAuditLogsQuery(int Page, int PageSize);
