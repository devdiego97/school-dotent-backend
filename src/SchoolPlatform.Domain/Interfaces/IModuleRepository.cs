using SchoolPlatform.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Domain.Interfaces
{
    public  interface IModuleRepository
    {
        Task<List<Module>> ListAsync();
        Task<Module?> FindIdAsync(Guid id);
        Task<Module?> PatchAsync(Module module);
        Task AddAsync(Module module);
        Task DeleteAsync(Module module);

    }
}
