using LeagueManager.Application.Abstractions;
using LeagueManager.Application.DTOs.Clubs;


namespace LeagueManager.Application.Features.Clubs.Commands.UpdateClub
{
    public sealed record UpdateClubCommand(
        Guid ClubId,
        UpdateClubDto Dto,
        string? UpdatedBy) : ICommand;

}
