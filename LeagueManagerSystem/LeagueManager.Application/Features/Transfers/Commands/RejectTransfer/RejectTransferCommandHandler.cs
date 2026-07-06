using LeagueManager.Application.Abstractions;
using LeagueManager.Application.Exceptions;
using LeagueManager.Application.IRepositories;

namespace LeagueManager.Application.Features.Transfers.Commands.RejectTransfer
{
    public sealed class RejectTransferCommandHandler(IUnitOfWork _unitOfWork) : ICommandHandler<RejectTransferCommand>
    {

        public async Task Handle(RejectTransferCommand request, CancellationToken ct)
        {
            var transfer = await _unitOfWork.Transfers.GetByIdAsync(request.TransferId);

            if (transfer is null)
                throw new NotFoundException("Transfer", request.TransferId);

            transfer.Reject(request.Reason, request.UserId);

            await _unitOfWork.SaveAsync();
        }
    }
}
