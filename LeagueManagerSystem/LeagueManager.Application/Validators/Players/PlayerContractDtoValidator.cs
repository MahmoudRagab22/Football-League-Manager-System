using FluentValidation;
using LeagueManager.Application.DTOs.Players;

namespace LeagueManager.Application.Validators.Players
{
    public sealed class PlayerContractDtoValidator : AbstractValidator<PlayerContractDto>
    {
        public PlayerContractDtoValidator()
        {
            RuleFor(x => x.SalaryPerMonth)
            .GreaterThan(0);

            RuleFor(x => x)
                .Must(x => x.EndDate == null || x.EndDate > x.StartDate)
                .WithMessage("EndDate must be greater than StartDate");
        }
    }
}
