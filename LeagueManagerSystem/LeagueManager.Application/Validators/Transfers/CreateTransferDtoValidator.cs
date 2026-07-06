using FluentValidation;
using LeagueManager.Application.DTOs.Transfers;

namespace LeagueManager.Application.Validators.Transfers
{
    public sealed class CreateTransferDtoValidator : AbstractValidator<CreateTransferDto>
    {
        public CreateTransferDtoValidator()
        {
            RuleFor(x => x.PlayerId)
            .NotEmpty();

            RuleFor(x => x.ToClubId)
                .NotEmpty();

            RuleFor(x => x)
                .Must(x => x.FromClubId != x.ToClubId)
                .WithMessage("Cannot transfer to the same club");

            RuleFor(x => x.TransferFee)
                .GreaterThanOrEqualTo(0);

            RuleFor(x => x)
                .Must(x => x.FromClubId != null || x.TransferFee == 0)
                .WithMessage("Free agent should not have transfer fee");
        }
    }
}
