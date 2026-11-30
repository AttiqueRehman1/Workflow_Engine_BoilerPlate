namespace Wfe.Contracts.Common;

/// <summary>One page of a list result.</summary>
public sealed record PagedResponse<T>
{
    public required IReadOnlyList<T> Items { get; init; }

    public required int Page { get; init; }

    public required int PageSize { get; init; }

    public required long Total { get; init; }
}
