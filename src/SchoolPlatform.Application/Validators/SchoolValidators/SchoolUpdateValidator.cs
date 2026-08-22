using FluentValidation;
using SchoolPlatform.Application.DTOS.SchoolDTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Application.Validators.SchoolValidators
{
    public  class SchoolRequestUpdateValidator : AbstractValidator<SchoolRequestUpdateDto>
    {
        public SchoolRequestUpdateValidator()
            {
                RuleFor(x => x.Name)
                    .MaximumLength(50)
                    .When(x => x.Name is not null)
                    .WithMessage("O nome da escola deve possuir no máximo 50 caracteres.");

                RuleFor(x => x.About)
                    .MaximumLength(700)
                    .When(x => x.About is not null)
                    .WithMessage("A descrição da escola deve possuir no máximo 700 caracteres.");

                RuleFor(x => x.Email)
                    .EmailAddress()
                    .When(x => x.Email is not null)
                    .WithMessage("Informe um e-mail válido.")
                    .MaximumLength(254)
                    .When(x => x.Email is not null)
                    .WithMessage("O e-mail deve possuir no máximo 254 caracteres.");

                RuleFor(x => x.Phone)
                    .Matches(@"^(?:\+55\s?)?(?:\(?[1-9]{2}\)?\s?)?9\d{4}[-\s]?\d{4}$")
                    .When(x => x.Phone is not null)
                    .WithMessage("Informe um celular brasileiro válido.");

                RuleFor(x => x.LogoUrl)
                    .MaximumLength(900)
                    .When(x => x.LogoUrl is not null)
                    .WithMessage("A URL da logo deve possuir no máximo 900 caracteres.");

                RuleFor(x => x.ColorPrimary)
                    .MaximumLength(10)
                    .When(x => x.ColorPrimary is not null)
                    .WithMessage("A cor primária deve possuir no máximo 10 caracteres.");

                RuleFor(x => x.ColorSecondary)
                    .MaximumLength(10)
                    .When(x => x.ColorSecondary is not null)
                    .WithMessage("A cor secundária deve possuir no máximo 10 caracteres.");
            }
        
    }
}
