using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using stock_dge.Models;

namespace stock_dge.validators
{
    public class AddSellValidator : AbstractValidator<Sell>
    {
        public AddSellValidator()
        {
            RuleFor(m => m.id_user)
                .NotEmpty()
                    .WithMessage("O usuário não deve ser nulo!");
            RuleFor(m => m.id_item)
                .NotEmpty()
                    .WithMessage("O item não deve ser nulo!");
            RuleFor(m => m.qtd)
                .NotEmpty()
                    .WithMessage("A quantidade não deve ser nula!");
            RuleFor(m => m.date)
                .NotEmpty()
                    .WithMessage("A data não deve ser nulo!");
            RuleFor(m => m.client)
                .NotEmpty()
                    .WithMessage("O cliente não deve ser nulo!");
        }
    }
}
