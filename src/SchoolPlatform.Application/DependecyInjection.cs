using MapsterMapper;
using Microsoft.Extensions.DependencyInjection;
using SchoolPlatform.Application.Interfaces;
using SchoolPlatform.Application.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IMapper, ServiceMapper>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ISchoolService, SchoolService>();

            return services;
        }
    }
}
