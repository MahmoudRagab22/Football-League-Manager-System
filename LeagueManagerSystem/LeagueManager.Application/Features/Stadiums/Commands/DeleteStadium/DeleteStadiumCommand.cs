using LeagueManager.Application.Abstractions;
using LeagueManager.Application.DTOs.Stadiums;

namespace LeagueManager.Application.Features.Stadiums.Commands.DeleteStadium
{
    public sealed record DeleteStadiumCommand(
        Guid Id,
        string? UserId) : ICommand;

}
