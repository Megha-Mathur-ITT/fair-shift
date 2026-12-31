using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace FairShift.WebAPI.Extensions;

public static class OpenApiExtensions
{
    private const string BearerSchemeName = "Bearer";

    public static IServiceCollection AddOpenApiWithJwt(this IServiceCollection services)
    {
        services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer((document, _, _) =>
            {
                document.Components ??= new OpenApiComponents();
                document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
                document.Components.SecuritySchemes[BearerSchemeName] = new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Description = "Paste the token from POST /api/auth/login."
                };
                document.Security ??= [];
                document.Security.Add(new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference(BearerSchemeName, document)] = []
                });
                document.Info.Description =
                    "FairShift volunteer shift planner. Log in with POST /api/auth/login, then paste the token.";
                return Task.CompletedTask;
            });
            options.AddOperationTransformer<OpenApiExamples>();
        });
        return services;
    }

    public static WebApplication UseSwaggerUiWithJwt(this WebApplication app)
    {
        app.MapOpenApi();
        app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "FairShift API v1"));
        return app;
    }
}
