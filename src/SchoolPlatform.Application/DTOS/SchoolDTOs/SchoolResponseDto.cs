using SchoolPlatform.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Application.DTOS.SchoolDTOs
{
    public record SchoolResponseDto
    (
        Guid Id,
        Guid IdAdmin,
        string Name,
        string About,
        string Email,
        string Phone,
        string ColorPrimary,
        string ColorSecondary,
        string? LogoUrl,
        User? Admin
    );
}
