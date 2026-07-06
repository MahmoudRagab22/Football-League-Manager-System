using LeagueManager.Application.Abstractions;
using LeagueManager.Application.IRepositories;
using LeagueManager.Application.Mappings.ManualMappings.Leagues;

namespace LeagueManager.Application.Features.Leagues.Commands.CreateLeague
{
    public sealed class CreateLeagueCommandHandler(IUnitOfWork _unitOfWork) : ICommandHandler<CreateLeagueCommand, Guid>
    {
        public async Task<Guid> Handle(CreateLeagueCommand request, CancellationToken cancellationToken)
        {
            var league = LeagueMappings.ToEntity(request.Dto, request.UserId);

            await _unitOfWork.Leagues.AddAsync(league);
            await _unitOfWork.SaveAsync();

            return league.Id;
        }
    }
}
