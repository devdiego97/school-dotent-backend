using Mapster;
using SchoolPlatform.Application.DTOS.SchoolDTOs;
using SchoolPlatform.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Application.Mappings
{
    public class SchoolMapping : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<SchoolRequestCreateDto,School>();
            config.NewConfig<School,SchoolResponseDto>();
            config.NewConfig<School,SchoolRequestUpdateDto>().IgnoreNullValues(true);
         }
    }
}
