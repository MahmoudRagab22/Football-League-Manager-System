using LeagueManager.Application.Abstractions;
using LeagueManager.Application.Exceptions;
using LeagueManager.Application.IRepositories;
using LeagueManager.Application.Mappings.ManualMappings.Players;

namespace LeagueManager.Application.Features.Players.Commands.UpdatePlayer
{
    public sealed class UpdatePlayerCommandHandler(IUnitOfWork _unitOfWork) : ICommandHandler<UpdatePlayerCommand>
    {
        public async Task Handle(UpdatePlayerCommand request, CancellationToken ct)
        {
            var player = await _unitOfWork.Players.GetByIdAsync(request.Id);

            if (player is null)
                throw new NotFoundException("Player", request.Id);

            player.UpdateFromDto(request.Dto, request.UserId);

            await _unitOfWork.SaveAsync();
        }
    }
}
