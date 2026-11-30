using System.Net.Http.Json;
using System.Text.Json;

namespace Wfe.Api.IntegrationTests.Infrastructure;

internal static class ProblemJson
{
    public static async Task<string?> ReadCodeAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        response.Content.Headers.ContentType?.MediaType.ShouldBe("application/problem+json");
        var body = await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken);
        return body.TryGetProperty("code", out var code) ? code.GetString() : null;
    }
}
