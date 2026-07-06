using LeagueManager.Application.Abstractions;
using LeagueManager.Application.DTOs.Clubs;

namespace LeagueManager.Application.Features.Clubs.Queries.GetClub
{
    public sealed record GetClubByIdQuery(Guid Id) : IQuery<ClubDto?>
    {
    }
}
