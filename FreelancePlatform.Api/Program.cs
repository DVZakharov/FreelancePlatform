using FreelancePlatform.Api.Extensions;
using FreelancePlatform.Application;
using FreelancePlatform.Infrastructure;
using FreelancePlatform.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder
    .AddServiceDefaults()
    .ConfigureWolverine();

builder.Services
    .AddWolverineHttpServices()
    .AddOpenApiWithJwt()
    .AddJwtAuthentication(builder.Configuration)
    .AddGlobalExceptionHandling()
    .AddApplication()
    .AddInfrastructure(builder.Configuration, builder);

var app = builder.Build();

app.Use(async (ctx, next) =>
{
    ctx.Response.Headers.XContentTypeOptions = "nosniff";
    ctx.Response.Headers["Cross-Origin-Resource-Policy"] = "same-origin";
    ctx.Response.Headers.CacheControl = "no-store";
    await next();
});

app.MapDefaultEndpoints();
app.UseScalarUi(); 

app.UseExceptionHandler();

app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
}

app.MapWolverineHttpEndpoints();

app.Run();