namespace Wfe.Domain.Common;

/// <summary>Thrown when a domain invariant is broken. Carries a catalog error code.</summary>
public sealed class DomainException : Exception
{
    private const string DefaultCode = "domain.invariant";

    public DomainException()
    {
        Code = DefaultCode;
    }

    public DomainException(string message)
        : base(message)
    {
        Code = DefaultCode;
    }

    public DomainException(string message, Exception innerException)
        : base(message, innerException)
    {
        Code = DefaultCode;
    }

    public DomainException(string code, string message)
        : base(message)
    {
        Code = code;
    }

    public string Code { get; }
}
