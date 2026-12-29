

using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;
using Asp.Versioning;
using Asp.Versioning.ApiExplorer;

namespace E_Commerce.OpenApiTransformers;

public sealed class ApiVersioningTransformer(ApiVersionDescription description) : IOpenApiDocumentTransformer
{
    public ApiVersionDescription Description { get; } = description;

    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        document.Info = new()
        {
            Title = "E-Commerce API",
            Version = Description.ApiVersion.ToString(),
            Description = $"API Description.{(Description.IsDeprecated ? " This API version has been deprecated." : string.Empty)}",
        };

        return Task.CompletedTask;
    }
}