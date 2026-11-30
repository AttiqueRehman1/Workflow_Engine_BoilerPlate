using System.Text.Json;
using System.Text.Json.Serialization;

namespace Wfe.Api.IntegrationTests.Infrastructure;

/// <summary>The API's wire format: camelCase with enums as strings.</summary>
internal static class TestJson
{
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };
}
