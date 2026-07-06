namespace LeagueManager.Application.DTOs.Leagues
{
    public sealed record LeagueDto
    {
        public required Guid Id { get; init; }
        public required string Name { get; init; }
        public required int SeasonYear { get; init; }
        public required DateTime CreatedAt { get; init; }
        public DateTime? UpdatedAt { get; init; }
        public string? CreatedBy { get; init; }
        public string? UpdatedBy { get; init; }
    }
}
