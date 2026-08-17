using SchoolPlatform.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<List<User>> ListAsync();
        Task<User?> FindIdAsync(Guid id);
        Task AddAsync(User user);
        Task DeleteAsync(User user);
    }
}
