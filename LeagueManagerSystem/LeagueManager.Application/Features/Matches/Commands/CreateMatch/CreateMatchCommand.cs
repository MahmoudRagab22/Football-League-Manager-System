using LeagueManager.Application.Abstractions;
using LeagueManager.Application.DTOs.Matches;

namespace LeagueManager.Application.Features.Matches.Commands.CreateMatch
{
    public sealed record CreateMatchCommand(
       CreateMatchDto Dto,
       string? UserId) : ICommand<Guid>;
}
