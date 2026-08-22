using FluentValidation;
using SchoolPlatform.Application.DTOS.UserDTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Application.Validators.UserValidators
{
   public class UserResponseValidator:AbstractValidator<UserResponseDto>
    {
        public UserResponseValidator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Id is required.");
            RuleFor(x => x.Name).NotEmpty().WithMessage("Nome é obrigatório");
            RuleFor(x => x.Phone).NotEmpty().WithMessage("Telefone  é opcional");
            RuleFor(x => x.Password).Empty().WithMessage("Senha  é obrigatório");
            RuleFor(x => x.Email).NotEmpty().EmailAddress().WithMessage("Um email valido é obrigatório.");
            RuleFor(x => x.Role).NotEmpty().IsInEnum().WithMessage("Role is required.");
        }
    }
}
