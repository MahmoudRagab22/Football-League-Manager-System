using LeagueManager.Application.Abstractions;
using LeagueManager.Application.DTOs.Transfers;

namespace LeagueManager.Application.Features.Transfers.Commands.CreateTransfer
{
    public sealed record CreateTransferCommand(
        CreateTransferDto Dto,
        string? UserId) : ICommand<Guid>;
}
