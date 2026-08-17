using Microsoft.EntityFrameworkCore;
using SchoolPlatform.Infrastructure.Interfaces;
using SchoolPlatform.Infrastructure.Persistence.Seeds;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Infrastructure.Persistence.Context
{
    public class DatabaseInitializer : IDatabaseInitializer
    {
        private readonly AppDbContext _context;

        public DatabaseInitializer(AppDbContext context)
        {
            _context = context;
        }

        public async Task InitializeAsync()
        {
            await _context.Database.MigrateAsync();

            await DbSeed.SeedAsync(_context);
        }
    }
}
