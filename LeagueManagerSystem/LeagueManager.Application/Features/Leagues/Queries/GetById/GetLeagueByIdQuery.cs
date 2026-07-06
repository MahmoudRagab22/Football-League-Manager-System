using LeagueManager.Application.Abstractions;
using LeagueManager.Application.DTOs.Leagues;

namespace LeagueManager.Application.Features.Leagues.Queries.GetById
{
    public sealed record GetLeagueByIdQuery(Guid Id) : IQuery<LeagueDto?>;
}
