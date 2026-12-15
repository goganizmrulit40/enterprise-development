var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("autoservice-postgres");
var database = postgres.AddDatabase("autoservice-db");

var generator = builder.AddProject<Projects.AutoService_Generator>("generator")
    .WithHttpsEndpoint();

builder.AddProject<Projects.AutoService_Api>("autoservice-api")
    .WithReference(database)
    .WaitFor(database)
    .WithReference(generator)
    .WaitFor(generator)
    .WithUrlForEndpoint("http", url => url.DisplayText = "Swagger UI");

builder.Build().Run();
