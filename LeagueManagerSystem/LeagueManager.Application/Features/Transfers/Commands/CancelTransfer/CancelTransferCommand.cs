using LeagueManager.Application.Abstractions;

namespace LeagueManager.Application.Features.Transfers.Commands.CancelTransfer
{
    public sealed record CancelTransferCommand(
       Guid TransferId,
       string? UserId) : ICommand;
}
