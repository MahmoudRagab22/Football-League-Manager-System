using LeagueManager.Application.Abstractions;
using LeagueManager.Application.DTOs.Common;
using LeagueManager.Application.DTOs.Stadiums;

namespace LeagueManager.Application.Features.Stadiums.Queries.GetAll
{
    public sealed record GetStadiumsQuery(QueryParameters Parameters) : IQuery<PaginationResult<StadiumDto>>;
}
