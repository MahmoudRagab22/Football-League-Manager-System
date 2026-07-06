using LeagueManager.Application.Abstractions;
using LeagueManager.Application.DTOs.Stadiums;

namespace LeagueManager.Application.Features.Stadiums.Queries.GetById
{
    public sealed record GetStadiumByIdQuery(Guid Id) : IQuery<StadiumDto?>;
}
