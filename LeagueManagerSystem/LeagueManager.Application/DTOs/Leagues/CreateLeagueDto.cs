namespace LeagueManager.Application.DTOs.Leagues
{
    public sealed record CreateLeagueDto
    {
        public required string Name { get; init; }
        public required int SeasonYear { get; init; }
    }
}
