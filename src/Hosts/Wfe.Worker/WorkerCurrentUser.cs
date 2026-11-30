using Wfe.Application.Abstractions;

namespace Wfe.Worker;

/// <summary>Background jobs act as the system, recorded as "system" in audit and history rows.</summary>
internal sealed class WorkerCurrentUser : ICurrentUser
{
    public string? UserId => "system";

    public string? DisplayName => "System";

    public Guid? SessionId => null;
}
