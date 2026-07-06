using LeagueManager.Domain.Enums;

namespace LeagueManager.Application.DTOs.Common
{
    public sealed record QueryParameters
    {
        
        public string? Search { get; init; }
        public string? Sort { get; init; }
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;

        public Guid? LeagueId { get; init; }
        public Guid? StadiumId { get; init; }
        public PlayerPosition? Position { get; init; }
        public Guid? ClubId { get; init; }
        public int? SeasonYear { get; init; }
        public Guid? PlayerId { get; init; }
        public Guid? FromClubId { get; init; }
        public Guid? ToClubId { get; init; }
        public TransferStatus? TransferStatus { get; init; }
        public MatchStatus? MatchStatus { get; init; }
        public DateTime? FromDate { get; init; }
        public DateTime? ToDate { get; init; }

    }
}
