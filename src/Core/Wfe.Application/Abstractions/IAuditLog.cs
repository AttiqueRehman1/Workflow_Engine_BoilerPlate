using Wfe.Domain.Auditing;

namespace Wfe.Application.Abstractions;

/// <summary>
/// Records a configuration change in the current unit of work. The row is saved by
/// <see cref="IUnitOfWork.CommitAsync"/> together with the change itself.
/// </summary>
public interface IAuditLog
{
    void Record(AuditChange change);
}
