using LeagueManager.Application.Abstractions;
using LeagueManager.Application.Exceptions;
using LeagueManager.Application.IRepositories;

namespace LeagueManager.Application.Features.Players.Commands.DeletePlayer
{
    public sealed class DeletePlayerCommandHandler(IUnitOfWork _unitOfWork) : ICommandHandler<DeletePlayerCommand>
    {
        public async Task Handle(DeletePlayerCommand request, CancellationToken ct)
        {
            var player = await _unitOfWork.Players.GetByIdAsync(request.Id);

            if (player is null)
                throw new NotFoundException("Player", request.Id);

            player.MarkAsDeleted(request.UserId);

            await _unitOfWork.SaveAsync();
        }
    }
}
