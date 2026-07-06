
namespace LeagueManager.Application.DTOs.Clubs
{
    public sealed record CreateClubDto
    {
        public required string Name { get; init; } 
        public string? PhotoUrl { get; init; }
        public required int FoundedYear { get; init; }
        public string? WebsiteUrl { get; init; }
        public required Guid StadiumId { get; init; }
        public required Guid LeagueId { get; init; }

        public required AddressDto Address { get; init; }
        public SocialLinksDto? Links { get; init; }

    }
}
