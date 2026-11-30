using Wfe.Application.Common;

namespace Wfe.Application.Abstractions;

/// <summary>Handles one read use case.</summary>
public interface IQueryHandler<in TQuery, TResult>
{
    Task<Result<TResult>> HandleAsync(TQuery query, CancellationToken cancellationToken);
}
