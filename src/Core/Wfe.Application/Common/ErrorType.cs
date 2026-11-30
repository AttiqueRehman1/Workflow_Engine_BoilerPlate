namespace Wfe.Application.Common;

/// <summary>The category of an expected failure. The API maps it to an HTTP status.</summary>
public enum ErrorType
{
    Validation = 0,
    NotFound = 1,
    Conflict = 2,
    Forbidden = 3,
    Unauthenticated = 4,
}
