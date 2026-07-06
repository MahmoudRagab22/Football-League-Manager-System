using FluentValidation;
using LeagueManager.Application.DTOs.Matches;

namespace LeagueManager.Application.Validators.Matches
{
    public sealed class RescheduleMatchDtoValidator : AbstractValidator<RescheduleMatchDto>
    {
        public RescheduleMatchDtoValidator()
        {
            RuleFor(x => x.NewDate)
               .Must(date => date > DateTime.UtcNow)
               .WithMessage("New date must be in the future");
        }
    }
}
