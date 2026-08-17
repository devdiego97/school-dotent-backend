 using SchoolPlatform.Domain.Entities;
using SchoolPlatform.Domain.Enums;
using SchoolPlatform.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Infrastructure.Persistence.Seeds.Modules
{
    public class UserSeed
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            var users = new List<User>()
            {
                new User("Diego Dutra Morais", "diegodm97@gmail.com","hweghweewferrrr",null,null,null,null,Role.Student),
                new User("Aline Dutra Morais", "alinesousa97@gmail.com","hweghweewferrrr",null,"10454264232",null,null,Role.Student),
                new User("Ingrid Moreira", "ingridmoreira@gmail.com","hweghweewferrrr",null,"56813019317",null,null,Role.Student),
                new User("Jonas Gomes Mendes", "jonasgomesmendes97@gmail.com","hweghweewferrrr",null,null,null,null,Role.Student),
                new User("Iago Gomes  Souza", "iagogomessouza97@gmail.com","hweghweewferrrr",null,null,null,null,Role.Admin),
                new User("Julia Gomes Mendes", "juliagomesmendes97@gmail.com","hweghweewferrrr",null,null,null,null,Role.Admin)

            };

            var existingEmails = await context.Users.Select(u => u.Email).ToListAsync();
            var usersToAdd = users
                .Where(u => !existingEmails.Contains(u.Email))
                .ToList();

            if (usersToAdd.Any())
            {
                context.Users.AddRange(usersToAdd);
                await context.SaveChangesAsync();
            }
        }
    }
}
