using Wfe.Domain.Common;

namespace Wfe.Domain.Auditing;

/// <summary>What changed: the action, the configuration item and its before and after JSON.</summary>
public sealed record AuditChange
{
    public AuditChange(string action, string targetType, string targetId, string? before, string? after)
    {
        RequireText(action, AuditLogEntry.MaxActionLength, "audit.action-invalid", "action");
        RequireText(targetType, AuditLogEntry.MaxTargetTypeLength, "audit.target-type-invalid", "target type");
        RequireText(targetId, AuditLogEntry.MaxTargetIdLength, "audit.target-id-invalid", "target id");

        if (before is null && after is null)
        {
            throw new DomainException("audit.state-required", "An audit entry needs a before or an after state.");
        }

        Action = action;
        TargetType = targetType;
        TargetId = targetId;
        Before = before;
        After = after;
    }

    public string Action { get; }

    public string TargetType { get; }

    public string TargetId { get; }

    public string? Before { get; }

    public string? After { get; }

    private static void RequireText(string value, int maxLength, string code, string name)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > maxLength)
        {
            throw new DomainException(code, $"The audit {name} must be 1 to {maxLength} characters.");
        }
    }
}
