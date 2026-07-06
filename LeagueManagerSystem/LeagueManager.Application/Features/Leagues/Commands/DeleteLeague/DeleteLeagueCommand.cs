using LeagueManager.Application.Abstractions;

namespace LeagueManager.Application.Features.Leagues.Commands.DeleteLeague
{
    public sealed record DeleteLeagueCommand(
        Guid LeagueId,
        string? UserId) : ICommand;

}
