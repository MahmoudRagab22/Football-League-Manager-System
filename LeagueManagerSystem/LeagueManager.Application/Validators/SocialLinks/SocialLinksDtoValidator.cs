using FluentValidation;
using LeagueManager.Application.DTOs.Clubs;

namespace LeagueManager.Application.Validators.SocialLinks
{
    public sealed class SocialLinksDtoValidator : AbstractValidator<SocialLinksDto>
    {
        public SocialLinksDtoValidator()
        {
            RuleFor(x => x.FacebookUrl)
            .Must(BeValidUrl)
            .When(x => !string.IsNullOrWhiteSpace(x.FacebookUrl));

            RuleFor(x => x.TwitterUrl)
                .Must(BeValidUrl)
                .When(x => !string.IsNullOrWhiteSpace(x.TwitterUrl));

            RuleFor(x => x.InstagramUrl)
                .Must(BeValidUrl)
                .When(x => !string.IsNullOrWhiteSpace(x.InstagramUrl));

            RuleFor(x => x.YoutubeUrl)
                .Must(BeValidUrl)
                .When(x => !string.IsNullOrWhiteSpace(x.YoutubeUrl));
        }
        private bool BeValidUrl(string? url)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out var uri)
                  && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
        }
    }
}
