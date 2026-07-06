using LeagueManager.Application.Abstractions;
using LeagueManager.Application.DTOs.Leagues;

namespace LeagueManager.Application.Features.Leagues.Commands.CreateLeague
{
    public sealed record CreateLeagueCommand(
        CreateLeagueDto Dto,
        string? UserId) : ICommand<Guid>;

}
