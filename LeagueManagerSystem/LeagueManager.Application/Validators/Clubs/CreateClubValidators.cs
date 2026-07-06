using FluentValidation;
using LeagueManager.Application.DTOs.Clubs;
using LeagueManager.Application.Validators.Addresses;
using LeagueManager.Application.Validators.SocialLinks;

namespace LeagueManager.Application.Validators.Clubs
{
    public sealed class CreateClubValidators : AbstractValidator<CreateClubDto>
    {
        public CreateClubValidators()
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

            RuleFor(c => c.WebsiteUrl)
                .Must(BeValidUrl)
                .When(c => !string.IsNullOrWhiteSpace(c.WebsiteUrl))
                .WithMessage("Invalid website URL");

            RuleFor(c => c.FoundedYear)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("{PropertyName} can't be null or empty.")
                .InclusiveBetween(1857, DateTime.UtcNow.Year)
                .WithMessage("{PropertyName} should be between 1857 and this year.");

            RuleFor(c => c.StadiumId)
                .NotEmpty()
                .WithMessage("{PropertyName} can't be null or empty.");

            RuleFor(c => c.LeagueId)
                .NotEmpty()
                .WithMessage("{PropertyName} can't be null or empty.");

            RuleFor(c => c.Address)
                .SetValidator(new AddressDtoValidator());

            RuleFor(c => c.Links)
                .SetValidator(new SocialLinksDtoValidator())
                .When(c => c.Links != null);

        }
        private bool BeValidUrl(string? url)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out var uri)
                  && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
        }
    }
}