using LeagueManager.Application.Abstractions;
using LeagueManager.Application.DTOs.Stadiums;

namespace LeagueManager.Application.Features.Stadiums.Commands.CreateStadium
{
    public sealed record CreateStadiumCommand(
        CreateStadiumDto Dto,
        string? UserId) : ICommand<Guid>
    {
    }
}
