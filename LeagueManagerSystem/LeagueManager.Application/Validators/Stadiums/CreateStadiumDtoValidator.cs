using FluentValidation;
using LeagueManager.Application.DTOs.Stadiums;
using LeagueManager.Application.Validators.Addresses;

namespace LeagueManager.Application.Validators.Stadiums
{
    public sealed class CreateStadiumDtoValidator : AbstractValidator<CreateStadiumDto>
    {
        public CreateStadiumDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(150);

            RuleFor(x => x.Capacity)
                .GreaterThanOrEqualTo(3000)
                .WithMessage("Stadium capacity must be at least 3000");

            RuleFor(x => x.PitchLength)
                .InclusiveBetween(90, 120);

            RuleFor(x => x.PitchWidth)
                .InclusiveBetween(45, 90);

            RuleFor(x => x)
                .Must(x => x.PitchLength > x.PitchWidth)
                .WithMessage("Pitch length must be greater than width");

            RuleFor(x => x.PhotoUrl)
                .Must(BeValidUrl)
                .When(x => !string.IsNullOrWhiteSpace(x.PhotoUrl));

            RuleFor(x => x.Address)
                .NotNull()
                .SetValidator(new AddressDtoValidator());
        }
        private bool BeValidUrl(string? url)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out var uri)
           && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
        }
    }
}
