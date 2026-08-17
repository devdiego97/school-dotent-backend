using SchoolPlatform.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Domain.Interfaces
{
    public  interface IClassroomRepositoy
    {
        Task<List<ClassRoom>> ListAsync();
        Task<ClassRoom?> FindIdAsync(Guid id);
        Task<ClassRoom?> PacthAsync(ClassRoom classroom);
        Task AddAsync(ClassRoom classroom);
        Task DeleteAsync(ClassRoom classroom);
    }
}
