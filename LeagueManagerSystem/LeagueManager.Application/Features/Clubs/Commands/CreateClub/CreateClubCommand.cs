using LeagueManager.Application.Abstractions;
using LeagueManager.Application.DTOs.Clubs;

namespace LeagueManager.Application.Features.Clubs.Commands.CreateClub
{
    public sealed record CreateClubCommand(
        CreateClubDto Dto,
        string? UserId) : ICommand<Guid>;
}
