using SchoolPlatform.Application.DTOS.UserDTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Application.Interfaces
{
    public interface IUserService
    {
        Task<List<CreateUserResponseDto>> GetListAsync();
        Task<CreateUserResponseDto?> getUserIdAsync(Guid id);
        Task<CreateUserResponseDto?> AddUserAsync(CreateUserRequestDto dto);
        Task DeleteUserAsync(Guid id);
    }
}
