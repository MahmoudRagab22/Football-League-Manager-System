using FluentValidation;
using LeagueManager.Application.DTOs.Clubs;

namespace LeagueManager.Application.Validators.Addresses
{
    public sealed class AddressDtoValidator : AbstractValidator<AddressDto>
    {
        public AddressDtoValidator()
        {
            RuleFor(x => x.Street)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("{PropertyName} can't be null or empty.")
                .MinimumLength(3)
                .WithMessage("{PropertyName} must be at least {MinLength} characters.")
                .MaximumLength(100)
                .WithMessage("{PropertyName} must not exceed {MaxLength} characters.")
                .Matches(@"^[\p{L}\d\s\-_]+$")
                .WithMessage("{PropertyName} can only contain letters, numbers, spaces, '-' and '_'.");

            RuleFor(x => x.City)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("{PropertyName} can't be null or empty.")
                .MinimumLength(3)
                .WithMessage("{PropertyName} must be at least {MinLength} characters.")
                .MaximumLength(50)
                .WithMessage("{PropertyName} must not exceed {MaxLength} characters.")
                .Matches(@"^[\p{L}\d\s\-_]+$")
                .WithMessage("{PropertyName} can only contain letters, numbers, spaces, '-' and '_'.");

            RuleFor(x => x.Country)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("{PropertyName} can't be null or empty.")
                .MinimumLength(3)
                .WithMessage("{PropertyName} must be at least {MinLength} characters.")
                .MaximumLength(50)
                .WithMessage("{PropertyName} must not exceed {MaxLength} characters.")
                .Matches(@"^[\p{L}\d\s\-_]+$")
                .WithMessage("{PropertyName} can only contain letters, numbers, spaces, '-' and '_'.");

            RuleFor(x => x.Zipcode)
                .Cascade(CascadeMode.Stop)
                .MinimumLength(5)
                .WithMessage("{PropertyName} must be at least {MinLength} characters.")
                .MinimumLength(10)
                .WithMessage("{PropertyName} must not exceed {MaxLength} characters.");

        }
    }
}
