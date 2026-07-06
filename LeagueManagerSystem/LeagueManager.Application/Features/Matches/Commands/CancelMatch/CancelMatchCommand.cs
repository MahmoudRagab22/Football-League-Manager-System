using LeagueManager.Application.Abstractions;

namespace LeagueManager.Application.Features.Matches.Commands.CancelMatch
{
    public sealed record CancelMatchCommand(
       Guid MatchId,
       string? UserId) : ICommand;
}
