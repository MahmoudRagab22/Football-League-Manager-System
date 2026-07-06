namespace LeagueManager.Application.DTOs.Matches
{
    public sealed record RescheduleMatchDto
    {
        public required DateTime NewDate { get; init; }
    }
}
