using LeagueManager.Application.Abstractions;
using LeagueManager.Application.IRepositories;
using LeagueManager.Application.Mappings.ManualMappings.Stadiums;

namespace LeagueManager.Application.Features.Stadiums.Commands.CreateStadium
{
    public sealed class CreateStadiumCommandHandler(IUnitOfWork _unitOfWork) : ICommandHandler<CreateStadiumCommand, Guid>
    {
        public async Task<Guid> Handle(
            CreateStadiumCommand request,
            CancellationToken cancellationToken)
        {
            var stadium = request.Dto.ToEntity(request.UserId);

            await _unitOfWork.Stadiums.AddAsync(stadium);
            await _unitOfWork.SaveAsync();

            return stadium.Id;
        }
    }
}
