namespace Wfe.Application.Common;

/// <summary>An expected failure with a catalog code from <c>ProblemCodes</c>.</summary>
public sealed record Error(string Code, string Message, ErrorType Type)
{
    /// <summary>Field-level messages for validation failures, keyed by camelCase field name.</summary>
    public IReadOnlyDictionary<string, string[]>? Fields { get; init; }
}
