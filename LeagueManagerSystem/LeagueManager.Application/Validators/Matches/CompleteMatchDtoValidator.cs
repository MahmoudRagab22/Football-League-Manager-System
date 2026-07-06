using FluentValidation;
using LeagueManager.Application.DTOs.Matches;


namespace LeagueManager.Application.Validators.Matches
{
    public sealed class CompleteMatchDtoValidator : AbstractValidator<CompleteMatchDto>
    {
        public CompleteMatchDtoValidator()
        {
            RuleFor(x => x.HomeGoals)
                .GreaterThanOrEqualTo(0);

            RuleFor(x => x.AwayGoals)
                .GreaterThanOrEqualTo(0);
        }
    }
}
