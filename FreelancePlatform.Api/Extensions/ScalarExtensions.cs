using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.OpenApi;
using Scalar.AspNetCore;

namespace FreelancePlatform.Api.Extensions;

public static class ScalarExtensions
{
    public static IServiceCollection AddOpenApiWithJwt(this IServiceCollection services)
    {
        const string scheme = JwtBearerDefaults.AuthenticationScheme; // "Bearer"

        services.AddEndpointsApiExplorer();

        services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer((document, context, ct) =>
            {
                document.Info.Title = "FreelancePlatform.Api";

                document.Components ??= new OpenApiComponents();
                document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
                document.Components.SecuritySchemes[scheme] = new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT"
                };

                document.Security =
                [
                    new OpenApiSecurityRequirement
                    {
                        [new OpenApiSecuritySchemeReference(scheme, document)] = []
                    }
                ];

                return Task.CompletedTask;
            });
        });

        return services;
    }

    public static WebApplication UseScalarUi(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.UseStaticFiles();
            app.MapOpenApi();
            app.MapScalarApiReference(options => options
                .WithTitle("FreelancePlatform.Api")
                .AddPreferredSecuritySchemes(JwtBearerDefaults.AuthenticationScheme)
                .WithJavaScriptConfiguration("/scalar-config.js"));
        }

        return app;
    }
}