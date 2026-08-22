using Mapster;
using SchoolPlatform.Application.DTOS.UserDTOs;
using SchoolPlatform.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Application.Mappings
{
    public class UserMappingConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<User, UserResponseDto>();
            config.NewConfig<UserRequestCreateDto,User>();
            config.NewConfig<UserRequestUpdateDto, User>().IgnoreNullValues(true);
        }
    }
}
