using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Application.DTOS.SchoolDTOs
{
    public record SchoolRequestCreateDto
    (
        Guid IdAdmin,
        string Name,
        string About,
        string Email,
        string Phone,
        string ColorPrimary,
        string ColorSecondary,
        string? LogoUrl

    );
}
