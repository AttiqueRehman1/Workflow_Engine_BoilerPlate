using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Wfe.Api.Hosting;

/// <summary>
/// Rewrites optional references (for example an optional enum) from <c>oneOf: [null, $ref]</c>
/// to <c>allOf: [$ref], nullable: true</c>, so generated clients see a nullable enum instead of
/// an empty wrapper class.
/// </summary>
internal sealed class NullableReferenceTransformer : IOpenApiDocumentTransformer
{
    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(document);

        foreach (var schema in document.Components?.Schemas?.Values.OfType<OpenApiSchema>() ?? [])
        {
            if (schema.Properties is null)
            {
                continue;
            }

            foreach (var (name, property) in schema.Properties.ToList())
            {
                if (property is OpenApiSchema { OneOf: { Count: 2 } oneOf }
                    && oneOf.OfType<OpenApiSchemaReference>().SingleOrDefault() is { } reference
                    && oneOf.OfType<OpenApiSchema>().Any(IsNullOnly))
                {
                    schema.Properties[name] = new OpenApiSchema { AllOf = [reference], Type = JsonSchemaType.Null };
                }
            }
        }

        return Task.CompletedTask;
    }

    /// <summary>The "null" branch: a schema whose only type is null (written as <c>enum: [null]</c> in OpenAPI 3.0).</summary>
    private static bool IsNullOnly(OpenApiSchema schema) => schema.Type == JsonSchemaType.Null;
}
