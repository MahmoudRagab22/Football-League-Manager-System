using LeagueManager.Application.Abstractions;
using LeagueManager.Application.DTOs.Players;

namespace LeagueManager.Application.Features.Players.Commands.UpdatePlayer
{
    public sealed record UpdatePlayerCommand(
        Guid Id,
        UpdatePlayerDto Dto,
        string? UserId) : ICommand;

}
