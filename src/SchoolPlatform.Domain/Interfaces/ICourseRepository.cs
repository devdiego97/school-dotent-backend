using SchoolPlatform.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Domain.Interfaces
{
    public interface ICourseRepository
    {
        Task<List<Course>> ListAsync();
        Task<Course?> FindIdAsync(Guid id);
        Task<Course?> PatchAsync(Course course);
        Task AddAsync(Course course);
        Task DeleteAsync(Course course);
    }
}
