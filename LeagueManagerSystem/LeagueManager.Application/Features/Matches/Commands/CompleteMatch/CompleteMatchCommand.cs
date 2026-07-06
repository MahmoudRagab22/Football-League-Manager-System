using LeagueManager.Application.Abstractions;

namespace LeagueManager.Application.Features.Matches.Commands.CompleteMatch
{
    public sealed record CompleteMatchCommand(
       Guid MatchId,
       int HomeGoals,
       int AwayGoals,
       string? UserId) : ICommand;
}
