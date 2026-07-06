using LeagueManager.Application.Abstractions;
using LeagueManager.Application.IRepositories;
using LeagueManager.Application.Mappings.ManualMappings.Matches;

namespace LeagueManager.Application.Features.Matches.Commands.CreateMatch
{
    public sealed class CreateMatchCommandHandler(IUnitOfWork _unitOfWork): ICommandHandler<CreateMatchCommand, Guid>
    {

        public async Task<Guid> Handle(CreateMatchCommand request, CancellationToken ct)
        {
            var match = request.Dto.ToEntity(request.UserId);

            await _unitOfWork.Matches.AddAsync(match);
            await _unitOfWork.SaveAsync();

            return match.Id;
        }
    }
}
