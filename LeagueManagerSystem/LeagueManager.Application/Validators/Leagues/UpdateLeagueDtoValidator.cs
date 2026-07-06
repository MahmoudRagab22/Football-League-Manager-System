using FluentValidation;
using LeagueManager.Application.DTOs.Leagues;

namespace LeagueManager.Application.Validators.Leagues
{
    public sealed class UpdateLeagueDtoValidator : AbstractValidator<UpdateLeagueDto>
    {
        public UpdateLeagueDtoValidator()
        {
            RuleFor(x => x.Name)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("{PropertyName} can't be null or empty.")
                .MinimumLength(3)
                .WithMessage("{PropertyName} must be at least {MinLength} characters.")
                .MaximumLength(100)
                .WithMessage("{PropertyName} must not exceed {MaxLength} characters.")
                .Matches(@"^[\p{L}\d\s\-_]+$")
                .WithMessage("{PropertyName} can only contain letters, numbers, spaces, '-' and '_'.");
        }
    }
}
