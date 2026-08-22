
using SchoolPlatform.Application.DTOS.UserDTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Application.Interfaces
{
    public interface IUserService
    {
        Task<List<UserResponseDto>> GetListAsync();
        Task<UserResponseDto?> getUserIdAsync(Guid id);
        Task<UserResponseDto?> AddUserAsync(UserRequestCreateDto dto);
        Task DeleteUserAsync(Guid id);
    }
}
