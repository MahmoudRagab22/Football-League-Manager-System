using LeagueManager.Application.Abstractions;
using LeagueManager.Application.DTOs.Clubs;
using LeagueManager.Application.DTOs.Common;

namespace LeagueManager.Application.Features.Clubs.Queries.GetAllClubs
{
    public sealed record GetClubsQuery(QueryParameters Parameters) : IQuery<PaginationResult<ClubDto>>;
    
}
