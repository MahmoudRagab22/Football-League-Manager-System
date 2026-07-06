using LeagueManager.Application.Abstractions;

namespace LeagueManager.Application.Features.Clubs.Commands.DeleteClub
{
    public sealed record DeleteClubCommand(
      Guid ClubId,
      string? UserId
    ) : ICommand;
}
