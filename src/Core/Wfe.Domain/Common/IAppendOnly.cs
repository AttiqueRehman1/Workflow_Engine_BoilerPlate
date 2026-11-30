namespace Wfe.Domain.Common;

/// <summary>
/// Marks an entity whose rows are never updated or deleted once written.
/// Persistence rejects any modification or deletion of an implementer.
/// </summary>
#pragma warning disable CA1040 // Marker interface: persistence enforces append-only rows by type.
public interface IAppendOnly;
#pragma warning restore CA1040
