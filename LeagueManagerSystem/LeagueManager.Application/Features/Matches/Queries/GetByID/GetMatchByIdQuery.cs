using LeagueManager.Application.Abstractions;
using LeagueManager.Application.DTOs.Matches;

namespace LeagueManager.Application.Features.Matches.Queries.GetByID
{
    public sealed record GetMatchByIdQuery(Guid Id) : IQuery<MatchDto?>;
}
