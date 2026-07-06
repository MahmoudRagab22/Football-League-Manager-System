using LeagueManager.Application.Abstractions;
using LeagueManager.Application.Exceptions;
using LeagueManager.Application.IRepositories;

namespace LeagueManager.Application.Features.Transfers.Commands.ApproveTransfer
{
    public sealed class ApproveTransferCommandHandler(IUnitOfWork _unitOfWork) : ICommandHandler<ApproveTransferCommand>
    {

        public async Task Handle(ApproveTransferCommand request, CancellationToken ct)
        {
            var transfer = await _unitOfWork.Transfers.GetByIdAsync(request.TransferId);

            if (transfer is null)
                throw new NotFoundException("Transfer", request.TransferId);

            var player = await _unitOfWork.Players.GetByIdAsync(transfer.PlayerId);

            if (player is null)
                throw new NotFoundException("Player", transfer.PlayerId);

            var fromClub = await _unitOfWork.Clubs.GetByIdAsync(transfer.FromClubId.Value);
            var toClub = await _unitOfWork.Clubs.GetByIdAsync(transfer.ToClubId);

            if (fromClub is null)
                throw new NotFoundException("Club", transfer.FromClubId);

            if (toClub is null)
                throw new NotFoundException("Club", transfer.ToClubId);

            if (transfer.FromClubId == transfer.ToClubId)
                throw new BadRequestException("Same club");

            var playersCount = await _unitOfWork.Players
                .CountAsync(p => p.ClubId == transfer.ToClubId);

            if (playersCount >= 25)
                throw new BadRequestException("Squad is full");

            // 🔥 approve
            transfer.Approve(request.UserId);

            player.AssignToClub(transfer.ToClubId);

            await _unitOfWork.SaveAsync();
        }
    }
}
