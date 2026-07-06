using LeagueManager.Application.Abstractions;
using LeagueManager.Application.IRepositories;
using LeagueManager.Application.Mappings.ManualMappings.Players;


namespace LeagueManager.Application.Features.Players.Commands.CreatePlayer
{
    public sealed class CreatePlayerCommandHandler(IUnitOfWork _unitOfWork) : ICommandHandler<CreatePlayerCommand, Guid>
    {
        public async Task<Guid> Handle(
            CreatePlayerCommand request,
            CancellationToken cancellationToken)
        {
            var player = request.Dto.ToEntity(request.UserId);

            await _unitOfWork.Players.AddAsync(player);
            await _unitOfWork.SaveAsync();

            return player.Id;
        }
    }
}
