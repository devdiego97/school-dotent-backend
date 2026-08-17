var builder = DistributedApplication.CreateBuilder(args);

var api = builder.AddProject<Projects.SchoolPlatform_Api>("api")
    .WithHttpHealthCheck("/health");

var postgres = builder.AddPostgres("postgres");

var SchoolDb = postgres.AddDatabase("SchoolDB");

var pgAdminEmail = builder.Configuration["PgAdmin:Email"];
var pgAdminPassword = builder.Configuration["PgAdmin:Password"];


builder.AddContainer("pgadmin", "dpage/pgadmin4")
    .WithEnvironment("PGADMIN_DEFAULT_EMAIL", pgAdminEmail!)
    .WithEnvironment("PGADMIN_DEFAULT_PASSWORD", pgAdminPassword!)
    .WithEndpoint(5050, targetPort: 80);



var migrator = builder.AddProject<Projects.SchoolPlatform_Migrator>("migrator")
    .WithReference(SchoolDb)
    .WaitFor(SchoolDb);

api.WithReference(SchoolDb)
    .WaitFor(migrator);

builder.Build().Run();
