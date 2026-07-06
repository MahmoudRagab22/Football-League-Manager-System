using LeagueManager.Application.Abstractions;
using LeagueManager.Application.Exceptions;
using LeagueManager.Application.IRepositories;
using LeagueManager.Application.Mappings.ManualMappings.Stadiums;

namespace LeagueManager.Application.Features.Stadiums.Commands.UpdateStadium
{
    public sealed record UpdateStadiumCommandHandler(IUnitOfWork _unitOfWork) : ICommandHandler<UpdateStadiumCommand>
    {
        public async Task Handle(
            UpdateStadiumCommand request,
            CancellationToken cancellationToken)
        {
            var stadium = await _unitOfWork.Stadiums.GetByIdAsync(request.Id);

            if (stadium == null)
                throw new NotFoundException("Stadium", request.Id);

            stadium.UpdateFromDto(request.Dto, request.UserId);
            await _unitOfWork.SaveAsync();
            
        }
    }
}
