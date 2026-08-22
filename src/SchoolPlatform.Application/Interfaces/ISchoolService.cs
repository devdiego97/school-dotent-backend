using SchoolPlatform.Application.DTOS.SchoolDTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Application.Interfaces
{
   public  interface ISchoolService
    {
        Task<List<SchoolResponseDto>> GetListAsync();
        Task<SchoolResponseDto?> GetAsync(Guid id);
        Task<SchoolResponseDto?> UpdateAsync(Guid id,SchoolRequestUpdateDto dto);
        Task<SchoolResponseDto?> AddSchoolAsync(SchoolRequestCreateDto dto);
        Task RemoveAsync(Guid id);

    }
}
