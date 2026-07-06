using LeagueManager.Application.Abstractions;
using LeagueManager.Application.DTOs.Players;

namespace LeagueManager.Application.Features.Players.Commands.CreatePlayer
{
    public sealed record CreatePlayerCommand(
        CreatePlayerDto Dto,
        string? UserId) : ICommand<Guid>;

}
