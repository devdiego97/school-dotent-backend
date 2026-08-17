using Microsoft.EntityFrameworkCore;
using SchoolPlatform.Domain.Entities;
using SchoolPlatform.Infrastructure.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Infrastructure.Persistence.Seeds.Modules
{
   public class SchoolSeeder
    {

        public static async Task SeedAsync(AppDbContext context)
        {

            var admin = await context.Users.SingleOrDefaultAsync(x => x.Email == "iagogomessouza97@gmail.com");
            var admin2 = await context.Users.SingleOrDefaultAsync(x => x.Email == "juliagomesmendes97@gmail.com");


            var schools = new List<School>
            {
                new School(admin!.Id,"FastEnglish",
                """
                                Na English School, acreditamos que aprender inglês vai muito além de memorizar palavras e regras gramaticais. Nosso objetivo é proporcionar uma experiência de aprendizado prática, dinâmica e alinhada às necessidades reais de cada aluno.

                Oferecemos um ambiente acolhedor, com professores preparados e uma metodologia focada no desenvolvimento das quatro principais habilidades: fala, escuta, leitura e escrita.

                Seja para viajar, estudar, conquistar novas oportunidades profissionais ou simplesmente se comunicar com mais confiança, ajudamos nossos alunos a transformar o inglês em uma ferramenta para alcançar seus objetivos.

                Aprenda inglês. Supere seus limites. Conquiste novas oportunidades.
                ""","fastenglishn@gmail.com","11986756664","#464B71","#DF301C",""),
                new School(admin2!.Id,"HouseTheEnglish",
                """
                                Na HouseTheEnglish School, acreditamos que aprender inglês vai muito além de memorizar palavras e regras gramaticais. Nosso objetivo é proporcionar uma experiência de aprendizado prática, dinâmica e alinhada às necessidades reais de cada aluno.

                Oferecemos um ambiente acolhedor, com professores preparados e uma metodologia focada no desenvolvimento das quatro principais habilidades: fala, escuta, leitura e escrita.

                Seja para viajar, estudar, conquistar novas oportunidades profissionais ou simplesmente se comunicar com mais confiança, ajudamos nossos alunos a transformar o inglês em uma ferramenta para alcançar seus objetivos.

                Aprenda inglês. Supere seus limites. Conquiste novas oportunidades.
                ""","housethenglishn@gmail.com","11986756664","#464B71","#DF301C","")

            };

            var existingEmails = await context.Schools.Select(x => x.Email).ToListAsync();
            var schoolToAdd = schools
                .Where(x => !existingEmails.Contains(x.Email))
                .ToList();

            if (schoolToAdd.Any())
            {
                context.Schools.AddRange(schoolToAdd);
                await context.SaveChangesAsync();
            }

        }
    }
}

