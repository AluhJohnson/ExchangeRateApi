using Exchangeate.Application.DTO;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exchangeate.Application.Validaor
{
    public class ConvertRequestValidator : AbstractValidator<ConvertRequestDTO>
    {
        public ConvertRequestValidator()
        {
            RuleFor(x => x.BaseCurrency)
                .NotNull()
                .NotEmpty().WithMessage("Base Currency is required")
                .Length(1, 3).WithMessage("Base Currency must be between 1 and 3 characters");
            //.WithMessage("Username must not exceed 50 characters");
            //RuleFor(x => x.).NotEmpty().NotNull().WithMessage("Role is required");

            RuleFor(x => x.Amount)
                .NotNull()
                .GreaterThan(0).WithMessage("Amount must be greater than 0");
        }
    }
}
