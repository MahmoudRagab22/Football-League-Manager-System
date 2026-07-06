namespace LeagueManager.Application.DTOs.Leagues
{
    public sealed record UpdateLeagueDto
    {
        public required string Name { get; init; }
    }
}
