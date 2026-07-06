using FluentValidation;
using LeagueManager.Application.DTOs.Players;

namespace LeagueManager.Application.Validators.Players
{
    public sealed class PlayerStatsDtoValidator : AbstractValidator<PlayerStatsDto>
    {
        public PlayerStatsDtoValidator()
        {
            RuleFor(x => x.Appearances)
                 .GreaterThanOrEqualTo(0);

            RuleFor(x => x.Goals)
                .GreaterThanOrEqualTo(0);

            RuleFor(x => x.Assists)
                .GreaterThanOrEqualTo(0);

            RuleFor(x => x)
                .Must(x => x.Appearances > 0 || (x.Goals == 0 && x.Assists == 0))
                .WithMessage("Player cannot have goals or assists without appearances");
        }
    }
}
