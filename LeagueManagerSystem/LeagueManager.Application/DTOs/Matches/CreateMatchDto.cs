namespace LeagueManager.Application.DTOs.Matches
{
    public sealed record CreateMatchDto
    {
        public required Guid HomeClubId { get; init; }
        public required Guid AwayClubId { get; init; }
        public required Guid StadiumId { get; init; }
        public required Guid LeagueId { get; init; }
        public required DateTime MatchDate { get; init; }
    }
}
