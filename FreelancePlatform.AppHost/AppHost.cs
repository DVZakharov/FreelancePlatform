var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithDataVolume("FreelancePlatform_PostgresData")
    .WithPgAdmin();

var freelanceDb = postgres.AddDatabase("freelancedb");

var api = builder.AddDotnetProject("api", "../FreelancePlatform.Api/FreelancePlatform.Api.csproj")
    .WithReference(freelanceDb)
    .WaitFor(freelanceDb);

builder.Build().Run();