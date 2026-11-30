using Wfe.Application.Common;

namespace Wfe.Application.Abstractions;

/// <summary>Handles one state-changing use case in a single transaction.</summary>
public interface ICommandHandler<in TCommand, TResult>
{
    Task<Result<TResult>> HandleAsync(TCommand command, CancellationToken cancellationToken);
}
