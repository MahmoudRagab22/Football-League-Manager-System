using LeagueManager.Domain.Entities.Marker;

namespace LeagueManager.Domain.ValueObjects
{
    public record SocialLinks : IValueObject
    {
        public string? FacebookUrl { get; init; }
        public string? TwitterUrl { get; init; }
        public string? InstagramUrl { get; init; }
        public string? YoutubeUrl { get; init; }

        private SocialLinks(){ }
    
        private SocialLinks(
            string? facebookUrl,
            string? twitterUrl,
            string? instagramUrl,
            string? youtubeUrl)
        {
            FacebookUrl = facebookUrl;
            TwitterUrl = twitterUrl;
            InstagramUrl = instagramUrl;
            YoutubeUrl = youtubeUrl;
        }
    
        public static SocialLinks Create(
            string? facebookUrl,
            string? twitterUrl,
            string? instagramUrl,
            string? youtubeUrl)
        {
            facebookUrl = string.IsNullOrWhiteSpace(facebookUrl) ? null : facebookUrl;
            twitterUrl = string.IsNullOrWhiteSpace(twitterUrl) ? null : twitterUrl;
            instagramUrl = string.IsNullOrWhiteSpace(instagramUrl) ? null : instagramUrl;
            youtubeUrl = string.IsNullOrWhiteSpace(youtubeUrl) ? null : youtubeUrl;

            ValidateUrl(facebookUrl, nameof(FacebookUrl));
            ValidateUrl(twitterUrl, nameof(TwitterUrl));
            ValidateUrl(instagramUrl, nameof(InstagramUrl));
            ValidateUrl(youtubeUrl, nameof(YoutubeUrl));

            return new SocialLinks(facebookUrl, twitterUrl, instagramUrl, youtubeUrl);
        }
    
        private static void ValidateUrl(string? url, string fieldName)
        {
            if (!string.IsNullOrWhiteSpace(url) && !Uri.IsWellFormedUriString(url, UriKind.Absolute))
            {
                throw new Exception($"{fieldName} is invalid From Links");
            }
        }
    }
}
