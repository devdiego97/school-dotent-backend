using SchoolPlatform.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Application.DTOS.UserDTOs
{
    public record UserResponseDto
 (
     Guid Id,
     string Name,
     string Email,
     string Password,
     string Phone,
     Role Role
  );
}
