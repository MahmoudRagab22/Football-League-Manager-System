using LeagueManager.Application.Abstractions;
using LeagueManager.Application.Exceptions;
using LeagueManager.Application.IRepositories;

namespace LeagueManager.Application.Features.Transfers.Commands.CancelTransfer
{
    public sealed class CancelTransferCommandHandler(IUnitOfWork _unitOfWork) : ICommandHandler<CancelTransferCommand>
    {
        public async Task Handle(CancelTransferCommand request, CancellationToken ct)
        {
            var transfer = await _unitOfWork.Transfers.GetByIdAsync(request.TransferId);

            if (transfer is null)
                throw new NotFoundException("Transfer", request.TransferId);

            transfer.Cancel(request.UserId);

            await _unitOfWork.SaveAsync();
        }
    }
}
