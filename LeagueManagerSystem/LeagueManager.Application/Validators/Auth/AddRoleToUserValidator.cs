using FluentValidation;
using LeagueManager.Application.DTOs.Auth;

namespace LeagueManager.Application.Validators.Auth
{
    public sealed class AddRoleToUserValidator : AbstractValidator<AddRoleToUserRequest>
    {
        public AddRoleToUserValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty()
                .WithMessage("{PropertyName} can't be null or empty");

            RuleFor(x => x.Role)
                .NotEmpty()
                .WithMessage("{PropertyName} can't be null or empty");
        }
    }
}
