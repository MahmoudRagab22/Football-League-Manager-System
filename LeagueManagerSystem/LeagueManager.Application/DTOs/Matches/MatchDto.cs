using LeagueManager.Domain.Enums;

namespace LeagueManager.Application.DTOs.Matches
{
    public sealed record MatchDto
    {
        public required Guid Id { get; init; }
        public required Guid HomeClubId { get; init; }
        public required Guid AwayClubId { get; init; }
        public required Guid StadiumId { get; init; }
        public required Guid LeagueId { get; init; }
        public required DateTime MatchDate { get; init; }
        public MatchScoreDto? Score { get; init; }
        public required MatchStatus Status { get; init; }
        public required DateTime CreatedAt { get; init; }
        public DateTime? UpdatedAt { get; init; }
        public string? CreatedBy { get; init; }
        public string? UpdatedBy { get; init; }
    }
    public sealed record MatchScoreDto
    {
        public required int HomeGoals { get; init; }
        public required int AwayGoals { get; init; }
    }
}
