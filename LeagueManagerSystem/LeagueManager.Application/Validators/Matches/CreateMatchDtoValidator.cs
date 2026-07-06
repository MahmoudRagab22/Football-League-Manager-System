using FluentValidation;
using LeagueManager.Application.DTOs.Matches;

namespace LeagueManager.Application.Validators.Matches
{
    public sealed class CreateMatchDtoValidator : AbstractValidator<CreateMatchDto>
    {
        public CreateMatchDtoValidator()
        {
            RuleFor(x => x.HomeClubId)
               .NotEmpty()
               .WithMessage("{PropertyName} can't be null or empty.");

            RuleFor(x => x.AwayClubId)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("{PropertyName} can't be null or empty.")
                .NotEqual(x => x.HomeClubId)
                .WithMessage("Home and Away clubs cannot be the same");

            RuleFor(x => x.StadiumId)
                .NotEmpty()
                .WithMessage("{PropertyName} can't be null or empty.");

            RuleFor(x => x.LeagueId)
                .NotEmpty()
                .WithMessage("{PropertyName} can't be null or empty.");

            RuleFor(x => x.MatchDate)
                .Must(BeFutureDate)
                .WithMessage("Match date must be in the future");
        }
        private bool BeFutureDate(DateTime date)
        {
            return date > DateTime.UtcNow;
        }
    }
}
