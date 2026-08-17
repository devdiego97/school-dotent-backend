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
            config.NewConfig<User, CreateUserResponseDto>()
            .MapWith(
                src => new CreateUserResponseDto(
                    src.Id,
                   src.Name,
                    src.Email,
                    src.Password,
                    src.Phone,
                    src.Role
                )
             );

            config.NewConfig<User, CreateUserRequestDto>()
           .MapWith(
               src => new CreateUserRequestDto(
                  src.Name,
                   src.Email,
                   src.Password,
                   src.Phone,
                   src.Role
               )
            );


            config.NewConfig<CreateUserRequestDto, User>()
             .MapWith(
                src => new User(
                   src.name,
                    src.email,
                    src.password,
                    null,
                    src.phone,
                   null,
                   null,
                   src.role

               )
            );




        }
    }
}
