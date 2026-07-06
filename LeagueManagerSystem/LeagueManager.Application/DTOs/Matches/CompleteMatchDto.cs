namespace LeagueManager.Application.DTOs.Matches
{
    public sealed record CompleteMatchDto
    {
        public required int HomeGoals { get; init; }
        public required int AwayGoals { get; init; }
    }
}
