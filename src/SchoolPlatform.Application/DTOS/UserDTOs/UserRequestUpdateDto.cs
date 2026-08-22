using SchoolPlatform.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Application.DTOS.UserDTOs
{
    public record UserRequestUpdateDto
     (
         string? Name,
         string? Email,
         string? Password,
         string? Phone,
         Role? Role
      );
}
