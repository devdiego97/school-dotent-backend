using Microsoft.EntityFrameworkCore;
using SchoolPlatform.Domain.Entities;
using SchoolPlatform.Domain.Enums;
using SchoolPlatform.Infrastructure.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Infrastructure.Persistence.Seeds.Modules
{
    public class CourseSeeder
    {
        public static async Task SeedAsync(AppDbContext context){


            var schoolOne = await context.Schools.SingleOrDefaultAsync(x => x.Email == "fastenglishn@gmail.com");
            var schoolTwo = await context.Schools.SingleOrDefaultAsync(x => x.Email == "housethenglishn@gmail.com");

            var courses = new List<Course>{
                new Course(
                    schoolOne!.Id,
                    "Inglês Para Iniciantes",
                    """
                         Comece sua jornada no aprendizado da língua inglesa de forma simples, prática e gradual. Neste curso, você aprenderá os fundamentos do inglês, incluindo vocabulário básico, frases do dia a dia, pronúncia, compreensão e comunicação em situações comuns.

                    Ideal para quem está começando do zero ou deseja construir uma base sólida para evoluir com confiança no inglês.
                    """,
                    null,0,
                    TypeCourse.Free


                  ),
                 new Course(
                    schoolTwo!.Id,
                    "Inglês Para Iniciantes",
                    """
                         Comece sua jornada no aprendizado da língua inglesa de forma simples, prática e gradual. Neste curso, você aprenderá os fundamentos do inglês, incluindo vocabulário básico, frases do dia a dia, pronúncia, compreensão e comunicação em situações comuns.

                    Ideal para quem está começando do zero ou deseja construir uma base sólida para evoluir com confiança no inglês.
                    """,
                    null,0,
                    TypeCourse.Free


                  )
            };

            var existingEmails = await context.Courses.Select(u => u.School.Email).ToListAsync();
            var courseToAdd = courses
                .Where(u => !existingEmails.Contains(u.School.Email))
                .ToList();

            if (courseToAdd.Any())
            {
                context.Courses.AddRange(courseToAdd);
                await context.SaveChangesAsync();
            }
        }


        

    }
}
