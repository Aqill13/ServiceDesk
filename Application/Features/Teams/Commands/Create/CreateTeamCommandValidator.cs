using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Teams.Commands.Create
{
    public class CreateTeamCommandValidator : AbstractValidator<CreateTeamCommand>  
    {
        public CreateTeamCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(100).WithMessage("Name must not exceed 100 characters.");
            RuleFor(x => x.Description)
                .MaximumLength(500).WithMessage("Description must not exceed 500 characters.");
        }
    }
}
