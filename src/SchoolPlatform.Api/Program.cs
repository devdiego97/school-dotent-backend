using FluentValidation.AspNetCore;
using Mapster;
using Microsoft.EntityFrameworkCore;
using SchoolPlatform.Api.Middlewares;
using SchoolPlatform.Application;
using SchoolPlatform.Application.Mappings;
using SchoolPlatform.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
var applicationAssembly = typeof(MapsterConfig).Assembly;
var config = TypeAdapterConfig.GlobalSettings;
config.Scan(applicationAssembly);
builder.Services.AddSingleton(config);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddApplication();
builder.Services.AddEndpointsApiExplorer();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddSwaggerGen();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddFluentValidationAutoValidation();

var app = builder.Build();
app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{

    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseMiddleware<ExceptionMiddleware>();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

public partial class Program
{
}