using System.Text.Json;
using Wfe.Client.Manage;

namespace Wfe.UI.Components.Shared;

/// <summary>
/// The <c>code</c> and field errors of a ProblemDetails response thrown by the generated client.
/// Screens map the code to a translated message; they never show the raw server text.
/// </summary>
public sealed record ApiProblem(string Code, IReadOnlyDictionary<string, string[]> Fields)
{
    public const string UnexpectedCode = "general.unexpected";

    public static ApiProblem From(Exception exception)
    {
        ArgumentNullException.ThrowIfNull(exception);

        // Declared error responses arrive already parsed, with an empty Response text: the
        // generated client streams the body into the typed Result.
        switch (exception)
        {
            case WfeApiException<ValidationProblemDetails> { Result: { } validation }:
                return new ApiProblem(
                    CodeOf(validation.AdditionalProperties),
                    (validation.Errors ?? new Dictionary<string, IReadOnlyList<string>>())
                        .ToDictionary(e => e.Key, e => e.Value.ToArray(), StringComparer.OrdinalIgnoreCase));
            case WfeApiException<ProblemDetails> { Result: { } problem }:
                return new ApiProblem(CodeOf(problem.AdditionalProperties), new Dictionary<string, string[]>());
        }

        if (exception is not WfeApiException { Response: { Length: > 0 } body })
        {
            return new ApiProblem(UnexpectedCode, new Dictionary<string, string[]>());
        }

        try
        {
            using var json = JsonDocument.Parse(body);
            var root = json.RootElement;
            var code = root.TryGetProperty("code", out var c) && c.ValueKind == JsonValueKind.String ? c.GetString()! : UnexpectedCode;
            var fields = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
            if (root.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Object)
            {
                foreach (var field in errors.EnumerateObject())
                {
                    fields[field.Name] = field.Value.EnumerateArray().Select(e => e.GetString() ?? string.Empty).ToArray();
                }
            }

            return new ApiProblem(code, fields);
        }
        catch (JsonException)
        {
            return new ApiProblem(UnexpectedCode, new Dictionary<string, string[]>());
        }
    }

    public bool HasField(string name) => Fields.ContainsKey(name);

    private static string CodeOf(IDictionary<string, object>? extensions) =>
        extensions is not null && extensions.TryGetValue("code", out var value) && value switch
        {
            JsonElement { ValueKind: JsonValueKind.String } element => element.GetString(),
            string text => text,
            _ => null,
        } is { Length: > 0 } code
            ? code
            : UnexpectedCode;

    /// <summary>
    /// True for every way an API call can fail that a screen must show instead of crash on: a
    /// ProblemDetails response, a connection or TLS failure, or a timeout. An unhandled exception
    /// ends the Blazor Server circuit, after which no button on the page responds.
    /// </summary>
    public static bool IsCallFailure(Exception exception) =>
        exception is WfeApiException or HttpRequestException or TaskCanceledException;
}
