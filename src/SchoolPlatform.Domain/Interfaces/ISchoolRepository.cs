using SchoolPlatform.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Domain.Interfaces
{
    public interface ISchoolRepository
    {
        Task<List<School>> ListAsync();
        Task<School?> FindIdAsync(Guid id);
        Task AddAsync(School school);
        Task<School?> PatchAsync(School school);
        Task DeleteAsync(School school);

    }
}
