using LeagueManager.Application.Abstractions;
using LeagueManager.Application.DTOs.Players;

namespace LeagueManager.Application.Features.Players.Queries.GetById
{
    public sealed record GetPlayerByIdQuery(Guid Id) : IQuery<PlayerDto?>;
}
