namespace LeagueManager.Application.DTOs.Clubs
{
    /// <summary>
    /// Represents club information.
    /// </summary>
    public sealed record ClubDto
    {

        public required Guid Id { get; init; }
        public required string Name { get; init; }
        public string? PhotoUrl { get; init; }
        public required int FoundedYear { get; init; }
        public string? WebsiteUrl { get; init; }
        public required Guid StadiumId { get; init; }
        public required Guid LeagueId { get; init; }
        public required DateTime CreatedAt { get; init; }
        public DateTime? UpdatedAt { get; init; }
        public string? CreatedBy { get; init; }
        public string? UpdatedBy { get; init; }
        public required AddressDto Address { get; init; }
        public SocialLinksDto? Links { get; init; }

    }
    public sealed record AddressDto
    {
        public required string Street { get; init; }
        public required string City { get; init; }
        public required string Country { get; init; }
        public string? Zipcode { get; init; }


    }
    public sealed record SocialLinksDto
    {
        public string? FacebookUrl { get; init; }
        public string? TwitterUrl { get; init; }
        public string? InstagramUrl { get; init; }
        public string? YoutubeUrl { get; init; }

    }
}
