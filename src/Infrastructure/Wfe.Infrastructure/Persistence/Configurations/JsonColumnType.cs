namespace Wfe.Infrastructure.Persistence.Configurations;

/// <summary>
/// The column type for raw JSON documents. Kept in one place so a SQL Server provider
/// can map the same columns to <c>nvarchar(max)</c> later (persistence.md).
/// </summary>
internal static class JsonColumnType
{
    public const string Value = "jsonb";
}
