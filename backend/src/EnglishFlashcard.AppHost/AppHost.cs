var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithPgAdmin()
    .AddDatabase("FlashcardDb", "flashcard_db");

builder.AddProject<Projects.EnglishFlashcard_Api>("api")
    .WithReference(postgres)
    .WaitFor(postgres);

builder.Build().Run();
