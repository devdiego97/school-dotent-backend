using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SchoolPlatform.Domain.Interfaces;
using SchoolPlatform.Infrastructure.Interfaces;
using SchoolPlatform.Infrastructure.Persistence.Context;
using SchoolPlatform.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            Console.WriteLine("=== Connection String ===");
            var connectionString = configuration.GetConnectionString("SchoolDB")
                ?? throw new InvalidOperationException(
                    "Connection string 'SchoolDB' não encontrada.");
            Console.WriteLine("========================");
            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(connectionString));


            //services.Configure<BrasilApiOptions>(configuration.GetSection(""));
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ISchoolRepository,SchoolRepository>();
            services.AddScoped<IDatabaseInitializer, DatabaseInitializer>();
            return services;
        }
    }
}
