using LeagueManager.Application.Abstractions;

namespace LeagueManager.Application.Features.Matches.Commands.ReschduleMatch
{
    public sealed record RescheduleMatchCommand(
      Guid MatchId,
      DateTime NewDate,
      string? UserId) : ICommand;
}
