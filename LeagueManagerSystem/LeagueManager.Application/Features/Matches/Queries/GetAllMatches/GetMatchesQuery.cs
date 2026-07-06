using LeagueManager.Application.Abstractions;
using LeagueManager.Application.DTOs.Common;
using LeagueManager.Application.DTOs.Matches;

namespace LeagueManager.Application.Features.Matches.Queries.GetAllMatches
{
    public sealed record GetMatchesQuery(QueryParameters Parameters) : IQuery<PaginationResult<MatchDto>>;
}
