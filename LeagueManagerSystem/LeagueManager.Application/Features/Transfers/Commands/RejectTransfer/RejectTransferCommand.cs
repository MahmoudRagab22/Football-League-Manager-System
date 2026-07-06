using LeagueManager.Application.Abstractions;

namespace LeagueManager.Application.Features.Transfers.Commands.RejectTransfer
{
    public sealed record RejectTransferCommand(
       Guid TransferId,
       string Reason,
       string? UserId) : ICommand;
}
