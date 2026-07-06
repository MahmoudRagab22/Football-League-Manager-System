using LeagueManager.Application.Abstractions;
using LeagueManager.Application.DTOs.Common;
using LeagueManager.Application.DTOs.Players;

namespace LeagueManager.Application.Features.Players.Queries.GetAll
{
    public sealed record GetPlayersQuery(QueryParameters Parameters) : IQuery<PaginationResult<PlayerDto>>;
}
