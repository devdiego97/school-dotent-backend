using Microsoft.EntityFrameworkCore;
using SchoolPlatform.Domain.Entities;
using SchoolPlatform.Domain.Interfaces;
using SchoolPlatform.Infrastructure.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Infrastructure.Repositories
{
    public class SchoolRepository : ISchoolRepository
 {

        private readonly AppDbContext _context;

        public SchoolRepository(AppDbContext context) => _context = context;

        public async Task AddAsync(School school)
        {
           await  _context.Schools.AddAsync(school);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(School school)
        {
            _context.Schools.Remove(school);
            await _context.SaveChangesAsync();
        }

        public async Task<School?> FindIdAsync(Guid id)
        {
          return await _context.Schools.Include(s => s.Admin).FirstOrDefaultAsync(x=>x.Id == id);
        }

        public async Task<List<School>> ListAsync()
        {
            return await _context.Schools.ToListAsync();
        }

        public async Task<School?> PatchAsync(School school)
        {
            var existingSchool = await this.FindIdAsync(school.Id);

            if (existingSchool is null)
                return null;

            existingSchool.Update(
                school.Name,
                school.About,
                school.Email,
                school.Phone,
                school.ColorPrimary,
                school.ColorSecondary,
                school.LogoUrl
            );

            return existingSchool;


        }
    }
}
