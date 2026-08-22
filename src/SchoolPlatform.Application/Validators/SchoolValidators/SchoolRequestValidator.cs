using FluentValidation;
using SchoolPlatform.Application.DTOS.SchoolDTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Application.Validators.SchoolValidators
{
    public class SchoolRequestCreateValidator : AbstractValidator<SchoolRequestCreateDto>
    {

        public SchoolRequestCreateValidator()
        {
            RuleFor(x => x.IdAdmin)
                .NotEmpty()
                .WithMessage("O administrador da escola é obrigatório.");

            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(50)
                .WithMessage("O nome da escola deve possuir no máximo 50 caracteres.");

            RuleFor(x => x.About)
                .NotEmpty()
                .MaximumLength(700)
                .WithMessage("A descrição da escola deve possuir no máximo 700 caracteres.");

            RuleFor(x => x.Email)
                 .NotEmpty()
                 .WithMessage("O e-mail é obrigatório.")
                 .EmailAddress()
                 .WithMessage("Informe um e-mail válido.")
                 .MaximumLength(254)
                 .WithMessage("O e-mail deve possuir no máximo 254 caracteres.");

            RuleFor(x => x.Phone)
                .NotEmpty()
                .WithMessage("O telefone é obrigatório.")
                .Matches(@"^(?:\+55\s?)?(?:\(?[1-9]{2}\)?\s?)?9\d{4}[-\s]?\d{4}$")
                .WithMessage("Informe um celular brasileiro válido.");

            RuleFor(x => x.LogoUrl)
                .NotEmpty()
                .MaximumLength(900)
                .WithMessage("A URL da logo deve possuir no máximo 900 caracteres.");

            RuleFor(x => x.ColorPrimary)
                .NotEmpty()
                .MaximumLength(10)
                .WithMessage("A cor primária deve possuir no máximo 10 caracteres.");

            RuleFor(x => x.ColorSecondary)
                .NotEmpty()
                .MaximumLength(10)
                .WithMessage("A cor secundária deve possuir no máximo 10 caracteres.");
        }

    }
}
