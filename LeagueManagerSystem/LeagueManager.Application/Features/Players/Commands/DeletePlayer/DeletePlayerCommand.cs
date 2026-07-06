using LeagueManager.Application.Abstractions;

namespace LeagueManager.Application.Features.Players.Commands.DeletePlayer
{
    public sealed record DeletePlayerCommand(
        Guid Id,
        string? UserId) : ICommand;

}
