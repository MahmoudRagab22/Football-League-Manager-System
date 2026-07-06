using LeagueManager.Application.Abstractions;
using LeagueManager.Application.DTOs.Common;
using LeagueManager.Application.DTOs.Leagues;

namespace LeagueManager.Application.Features.Leagues.Queries.GetAllLeagues
{
    public sealed record GetLeaguesQuery(QueryParameters Parameters) : IQuery<PaginationResult<LeagueDto>>;
}
