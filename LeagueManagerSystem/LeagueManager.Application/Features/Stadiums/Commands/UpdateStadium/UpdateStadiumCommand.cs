using LeagueManager.Application.Abstractions;
using LeagueManager.Application.DTOs.Stadiums;

namespace LeagueManager.Application.Features.Stadiums.Commands.UpdateStadium
{
    public sealed record UpdateStadiumCommand(
       Guid Id,
       UpdateStadiumDto Dto,
       string? UserId) : ICommand;
}
