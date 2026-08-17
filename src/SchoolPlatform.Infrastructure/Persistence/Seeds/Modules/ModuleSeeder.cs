using Microsoft.EntityFrameworkCore;
using SchoolPlatform.Domain.Entities;
using SchoolPlatform.Infrastructure.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Infrastructure.Persistence.Seeds.Modules
{
   public class ModuleSeeder 
    {
        public static async Task SeedAsync(AppDbContext  context)
        {
            var courses = await context.Courses.ToListAsync();
            var courseone = courses[0];
            var coursetwo = courses[1];

            var modules = new List<Module>{
                new Module(
                    courseone.Id,"Introdução ao curso",false
                ),
                 new Module(
                    courseone.Id,"Ferramentas do curso",false
                ),
                  new Module(
                    courseone.Id,"Conhecendo a Plataforma",false
                ),
                   new Module(
                    courseone.Id,"Ingles para o trabalho",false
                ),
                    new Module(
                    coursetwo.Id,"Introdução ao curso",false
                ),
                 new Module(
                    coursetwo.Id,"Ferramentas do curso",false
                ),
                  new Module(
                    coursetwo.Id,"Conhecendo a Plataforma",false
                ),
                   new Module(
                    coursetwo.Id,"Ingles para o trabalho",false
                )


            };



        }
    }
}
