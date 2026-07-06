using LeagueManager.Application.Abstractions;
using LeagueManager.Application.Exceptions;
using LeagueManager.Application.IRepositories;
using LeagueManager.Application.Mappings.ManualMappings.Leagues;

namespace LeagueManager.Application.Features.Leagues.Commands.UpdateLeague
{
    public sealed class UpdateLeagueCommandHandler(IUnitOfWork _unitOfWork) : ICommandHandler<UpdateLeagueCommand>
    {
        public async Task Handle(
            UpdateLeagueCommand request,
            CancellationToken cancellationToken)
        {
            var league = await _unitOfWork.Leagues.GetByIdAsync(request.LeagueId);

            if (league == null)
                throw new NotFoundException("League", request.LeagueId);

            league.UpdateFromDto(request.Dto, request.UserId);

            await _unitOfWork.SaveAsync();
        }
    }
}
