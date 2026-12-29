using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace E_Commerce.OpenApiTransformers;

//public sealed class BearerSecuritySchemeTransformer(IAuthenticationSchemeProvider authenticationSchemeProvider) : IOpenApiDocumentTransformer
//{
//    public async Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
//    {
//        var authenticationSchemes = await authenticationSchemeProvider.GetAllSchemesAsync();
//        if (authenticationSchemes.Any(authScheme => authScheme.Name == JwtBearerDefaults.AuthenticationScheme))
//        {
//            var requirements = new Dictionary<string, IOpenApiSecurityScheme>
//            {
//                ["Bearer"] = new OpenApiSecurityScheme
//                {
//                    Type = SecuritySchemeType.Http,
//                    Scheme = "bearer", // "bearer" refers to the header name here
//                    In = ParameterLocation.Header,
//                    BearerFormat = "JWT"
//                }
//            };

//            document.Components ??= new OpenApiComponents();
//            document.Components.SecuritySchemes = requirements;

//            // Apply it as a requirement for all operations
//            foreach (var operation in document.Paths.Values.SelectMany(path => path.Operations!))
//            {


//                operation.Value.Security ??= [];
//                operation.Value.Security.Add(new OpenApiSecurityRequirement
//                {
//                    [new OpenApiSecuritySchemeReference("Bearer", document)] = []
//                });

//            }
//        }
//    }
//}


public sealed class BearerSecuritySchemeTransformer : IOpenApiDocumentTransformer
{
    public Task TransformAsync(
        OpenApiDocument document,
        OpenApiDocumentTransformerContext context,
        CancellationToken cancellationToken)
    {
        document.Components ??= new OpenApiComponents();

        document.Components.SecuritySchemes ??=
            new Dictionary<string, IOpenApiSecurityScheme>();

        document.Components.SecuritySchemes["Bearer"] =
            new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT"
            };

        foreach (var path in document.Paths.Values)
        {
            foreach (var operation in path.Operations!.Values)
            {
                operation.Security ??= [];

                operation.Security.Add(
                    new OpenApiSecurityRequirement
                    {
                        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
                    });
            }
        }

        return Task.CompletedTask;
    }
}