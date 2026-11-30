namespace Wfe.Application.Common;

/// <summary>A validated page request. Every list query is paged with at most 200 items.</summary>
public sealed record PageRequest
{
    public const int MaxPageSize = 200;
    public const int DefaultPageSize = 50;

    private PageRequest(int page, int pageSize)
    {
        Page = page;
        PageSize = pageSize;
    }

    public int Page { get; }

    public int PageSize { get; }

    public int Skip => (Page - 1) * PageSize;

    public static Result<PageRequest> Create(int page, int pageSize)
    {
        if (page < 1 || pageSize < 1 || pageSize > MaxPageSize)
        {
            return Errors.Paging.Invalid(MaxPageSize);
        }

        return new PageRequest(page, pageSize);
    }
}
