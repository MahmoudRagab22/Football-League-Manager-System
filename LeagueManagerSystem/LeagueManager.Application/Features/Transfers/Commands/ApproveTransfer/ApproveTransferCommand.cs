using LeagueManager.Application.Abstractions;

namespace LeagueManager.Application.Features.Transfers.Commands.ApproveTransfer
{
    public sealed record ApproveTransferCommand(
       Guid TransferId,
       string? UserId) : ICommand;
}
