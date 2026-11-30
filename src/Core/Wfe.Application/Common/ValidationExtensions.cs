using FluentValidation;
using FluentValidation.Results;

namespace Wfe.Application.Common;

public static class ValidationExtensions
{
    /// <summary>Runs the validator; returns a validation <see cref="Error"/> with camelCase field keys, or null.</summary>
    public static async Task<Error?> ValidateToErrorAsync<T>(this IValidator<T> validator, T instance, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(validator);

        var result = await validator.ValidateAsync(instance, cancellationToken);
        return result.IsValid ? null : Errors.Validation(ToFields(result));
    }

    private static Dictionary<string, string[]> ToFields(ValidationResult result) =>
        result.Errors
            .GroupBy(e => CamelCase(e.PropertyName))
            .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).Distinct().ToArray());

    private static string CamelCase(string propertyName)
    {
        // Commands wrap the contract request ("Request.AdminEmail"); clients see "adminEmail".
        var name = propertyName.Split('.')[^1];
        return name.Length == 0 ? name : char.ToLowerInvariant(name[0]) + name[1..];
    }
}
