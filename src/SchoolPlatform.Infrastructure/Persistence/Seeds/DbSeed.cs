using SchoolPlatform.Infrastructure.Persistence.Context;
using SchoolPlatform.Infrastructure.Persistence.Seeds.Modules;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Infrastructure.Persistence.Seeds
{
    public class DbSeed
    {
        public static async Task SeedAsync(AppDbContext context)
        {

            await UserSeed.SeedAsync(context);
            await SchoolSeeder.SeedAsync(context);
            await CourseSeeder.SeedAsync(context);
            await ModuleSeeder.SeedAsync(context);

        }
    }
}
