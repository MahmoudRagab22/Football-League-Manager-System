using LeagueManager.Application.Abstractions;
using LeagueManager.Application.IRepositories;
using LeagueManager.Application.Mappings.ManualMappings.Clubs;

namespace LeagueManager.Application.Features.Clubs.Commands.CreateClub
{
    public sealed class CreateClubCommandHandler(IUnitOfWork _unitOfWork) : ICommandHandler<CreateClubCommand, Guid>
    {

        public async Task<Guid> Handle(CreateClubCommand request, CancellationToken cancellationToken)
        {
            var club = ClubMappings.ToEntity(request.Dto, request.UserId);

            await _unitOfWork.Clubs.AddAsync(club);
            await _unitOfWork.SaveAsync();

            return club.Id;
        }
    }
}
