using FluentValidation;
using LeagueManager.Application.DTOs.Transfers;

namespace LeagueManager.Application.Validators.Transfers
{
    public sealed class RejectTransferDtoValidator : AbstractValidator<RejectTransferDto>
    {
        public RejectTransferDtoValidator()
        {
            RuleFor(x => x.Reason)
                .NotEmpty()
                .MaximumLength(500);
        }
    }
}
