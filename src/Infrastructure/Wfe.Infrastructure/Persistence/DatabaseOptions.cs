using System.ComponentModel.DataAnnotations;

namespace Wfe.Infrastructure.Persistence;

/// <summary>
/// Configuration section <c>Database</c>. The connection string comes from user secrets
/// or the <c>Database__ConnectionString</c> environment variable, never appsettings.json.
/// </summary>
public sealed class DatabaseOptions
{
    public const string SectionName = "Database";

    [Required]
    public string ConnectionString { get; set; } = string.Empty;
}
