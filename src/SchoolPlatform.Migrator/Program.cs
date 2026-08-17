using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SchoolPlatform.Infrastructure;
using SchoolPlatform.Infrastructure.Interfaces;
using SchoolPlatform.Infrastructure.Persistence;
using SchoolPlatform.Infrastructure.Persistence.Context;
using SchoolPlatform.Infrastructure.Persistence.Seeds;


var builder = Host.CreateApplicationBuilder(args);

// Registra toda a  infraestrutura
builder.Services.AddInfrastructure(builder.Configuration);

// Cria o Host
using var host = builder.Build();

// Cria um escopo de DI
using var scope = host.Services.CreateScope();

// Obtém o serviço responsável pelas migrations
var initializer = scope.ServiceProvider
    .GetRequiredService<IDatabaseInitializer>();

Console.WriteLine("Aplicando migrations...");

// Executa migrations e seed
await initializer.InitializeAsync();

Console.WriteLine("Migrations aplicadas com sucesso.");

/*
 * var builder = Host.CreateApplicationBuilder(args);

// Registra os serviços da Infrastructure
builder.Services.AddInfrastructure(builder.Configuration);

using var host = builder.Build();

using var scope = host.Services.CreateScope();

var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

Console.WriteLine("Aplicando migrations...");

await dbContext.Database.MigrateAsync();
await DbSeed.SeedAsync(dbContext);
Console.WriteLine("Migrations aplicadas com sucesso.");


*/
