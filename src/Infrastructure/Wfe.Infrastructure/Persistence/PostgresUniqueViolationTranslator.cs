using Microsoft.EntityFrameworkCore;
using Npgsql;
using Wfe.Application.Abstractions;
using Wfe.Infrastructure.Persistence.Configurations;

namespace Wfe.Infrastructure.Persistence;

/// <summary>
/// PostgreSQL-specific: turns a unique-constraint violation (SQLSTATE 23505) into the
/// <see cref="UniqueKeys"/> name use cases understand. A SQL Server provider gets its own translator.
/// </summary>
internal static class PostgresUniqueViolationTranslator
{
    private const string UniqueViolation = "23505";

    private static readonly Dictionary<string, string> KeysByConstraint = new(StringComparer.Ordinal)
    {
        [TenantConfiguration.CodeIndexName] = UniqueKeys.TenantCode,
        [PortalUserConfiguration.EmailIndexName] = UniqueKeys.PortalUserEmail,
        [PortalUserConfiguration.UserNameIndexName] = UniqueKeys.PortalUserEmail,
    };

    public static string? Translate(DbUpdateException exception) =>
        exception.InnerException is PostgresException { SqlState: UniqueViolation } postgres
        && postgres.ConstraintName is { } constraint
        && KeysByConstraint.TryGetValue(constraint, out var key)
            ? key
            : null;
}
