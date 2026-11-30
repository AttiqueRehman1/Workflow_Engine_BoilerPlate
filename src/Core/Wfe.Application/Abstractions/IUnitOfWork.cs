namespace Wfe.Application.Abstractions;

/// <summary>Commits every change of the current use case, including audit and outbox rows, in one transaction.</summary>
public interface IUnitOfWork
{
    Task CommitAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Commits, or returns the <see cref="UniqueKeys"/> name of the unique constraint that blocked it
    /// (a concurrent duplicate). Nothing is saved in that case.
    /// </summary>
    Task<string?> TryCommitAsync(CancellationToken cancellationToken);
}
