namespace Wfe.Application.Abstractions;

/// <summary>The current time. Use this instead of <c>DateTime.UtcNow</c> outside Infrastructure.</summary>
public interface IClock
{
    DateTimeOffset UtcNow { get; }
}
