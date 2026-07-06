using FluentValidation;
using LeagueManager.Application.DTOs.Players;


namespace LeagueManager.Application.Validators.Players
{
    public sealed class CreatePlayerDtoValidator : AbstractValidator<CreatePlayerDto>
    {
        public CreatePlayerDtoValidator()
        {
            RuleFor(c => c.Name)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("{PropertyName} can't be null or empty.")
                .MinimumLength(3)
                .WithMessage("{PropertyName} must be at least {MinLength} characters.")
                .MaximumLength(100)
                .WithMessage("{PropertyName} must not exceed {MaxLength} characters.")
                .Matches(@"^[\p{L}\d\s\-_]+$")
                .WithMessage("{PropertyName} can only contain letters, numbers, spaces, '-' and '_'.");

            RuleFor(c => c.PhotoUrl)
                .Must(BeValidUrl)
                .When(c => !string.IsNullOrWhiteSpace(c.PhotoUrl))
                .WithMessage("Invalid photo URL");

            RuleFor(x => x.Nationality)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MinimumLength(5)
                .WithMessage("{PropertyName} must be at least {MinLength} characters.")
                .MaximumLength(100)
                .WithMessage("{PropertyName} must not exceed {MaxLength} characters.")
                .Matches(@"^[\p{L}\d\s\-_]+$")
                .WithMessage("{PropertyName} can only contain letters, numbers, spaces, '-' and '_'.");

            RuleFor(x => x.Position)
                .NotEmpty()
                .IsInEnum();

            RuleFor(x => x.ShirtNo)
                .InclusiveBetween(1, 99)
                .When(x => x.ShirtNo.HasValue);

            RuleFor(x => x.HeightInCm)
                .GreaterThanOrEqualTo(145)
                .When(x => x.HeightInCm.HasValue);

            RuleFor(x => x.WeightInKg)
                .GreaterThanOrEqualTo(40)
                .When(x => x.WeightInKg.HasValue);

            RuleFor(x => x.BirthDate)
                .Must(BeValidBirthDate)
                .When(x => x.BirthDate.HasValue);


            RuleFor(x => x.ClubId)
                .NotEmpty()
                .When(x => x.ClubId.HasValue);

            // Stats
            RuleFor(x => x.Stats)
                .SetValidator(new PlayerStatsDtoValidator()!)
                .When(x => x.Stats is not null);

            // Contract
            RuleFor(x => x.Contract)
                .SetValidator(new PlayerContractDtoValidator()!)
                .When(x => x.Contract is not null);
        }
        private bool BeValidBirthDate(DateOnly? date)
        {
            return date <= DateOnly.FromDateTime(DateTime.UtcNow);
        }
        private bool BeValidUrl(string? url)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out var uri)
           && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
        }
    }
}
