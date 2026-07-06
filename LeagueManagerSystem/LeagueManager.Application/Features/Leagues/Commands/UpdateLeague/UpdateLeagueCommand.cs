using LeagueManager.Application.Abstractions;
using LeagueManager.Application.DTOs.Leagues;

namespace LeagueManager.Application.Features.Leagues.Commands.UpdateLeague
{
    public sealed record UpdateLeagueCommand(
        Guid LeagueId,
        UpdateLeagueDto Dto,
        string? UserId) : ICommand;
}
