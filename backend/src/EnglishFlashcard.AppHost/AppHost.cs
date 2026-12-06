var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithPgAdmin()
    .WithDataVolume()
    .AddDatabase("FlashcardDb", "flashcard_db");

// Set via: dotnet user-secrets set "Parameters:jwt-key" "<long random secret>" (AppHost project)
var jwtKey = builder.AddParameter("jwt-key", secret: true);

var api = builder.AddProject<Projects.EnglishFlashcard_Api>("api")
    .WithReference(postgres)
    .WaitFor(postgres)
    .WithEnvironment("Jwt__Key", jwtKey)
    .WithHttpHealthCheck("/health");

builder.AddJavaScriptApp("frontend", "../../../frontend", "start")
    .WithReference(api)
    .WaitFor(api)
    .WithHttpEndpoint(env: "PORT")
    .WithExternalHttpEndpoints();

builder.Build().Run();
