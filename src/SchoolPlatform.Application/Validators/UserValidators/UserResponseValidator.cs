using FluentValidation;
using SchoolPlatform.Application.DTOS.UserDTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Application.Validators.UserValidators
{
   public class UserResponseValidator:AbstractValidator<CreateUserResponseDto>
    {
        public UserResponseValidator()
        {
            RuleFor(x => x.id).NotEmpty().WithMessage("Id is required.");
            RuleFor(x => x.name).NotEmpty().WithMessage("Nome é obrigatório");
            RuleFor(x => x.phone).NotEmpty().WithMessage("Telefone  é opcional");
            RuleFor(x => x.password).Empty().WithMessage("Senha  é obrigatório");
            RuleFor(x => x.email).NotEmpty().EmailAddress().WithMessage("Um email valido é obrigatório.");
            RuleFor(x => x.role).NotEmpty().IsInEnum().WithMessage("Role is required.");
        }
    }
}
