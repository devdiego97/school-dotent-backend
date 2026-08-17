using SchoolPlatform.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Application.DTOS.UserDTOs
{
    public record CreateUserRequestDto
    (
        string name,
        string email,
        string password,
        string phone,
        Role role
     );
}
